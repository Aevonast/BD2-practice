using System.Data.Common;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Practice.BoardGameRental;

/// <summary>Запускает выбранную реализацию команд каталога.</summary>
internal static class Program
{
	/// <summary>Читает конфигурацию и выполняет одну команду.</summary>
	private static async Task<int> Main(string[] args)
	{
		if (args.Length == 0 || args is ["--help"])
		{
			PrintUsage();
			return 0;
		}

		string provider = args[0].ToLowerInvariant();
		if (args.Length < 2 || provider is not ("ado" or "ef"))
		{
			PrintUsage();
			return 2;
		}

		using var cancellation = new CancellationTokenSource();
		ConsoleCancelEventHandler cancelHandler = (_, eventArgs) =>
		{
			eventArgs.Cancel = true;
			cancellation.Cancel();
		};
		Console.CancelKeyPress += cancelHandler;

		try
		{
			using var configuration = new ConfigurationManager();
			configuration.SetBasePath(AppContext.BaseDirectory)
				.AddJsonFile("appsettings.json")
				.AddEnvironmentVariables();

			string? connectionString = configuration.GetConnectionString("BoardGameRental");
			if (string.IsNullOrWhiteSpace(connectionString))
			{
				throw new InvalidOperationException("Задайте строку подключения ConnectionStrings:BoardGameRental.");
			}

			string[] command = args[1..];
			if (provider == "ado")
			{
				return await ExecuteAsync(new AdoGameRepository(connectionString), command, cancellation.Token);
			}

			DbContextOptions<GameDbContext> options = new DbContextOptionsBuilder<GameDbContext>()
				.UseSqlServer(connectionString)
				.Options;

			await using var context = new GameDbContext(options);
			return await ExecuteAsync(new EfGameRepository(context), command, cancellation.Token);
		}
		catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
		{
			Console.Error.WriteLine("Выполнение отменено.");
			return 130;
		}
		catch (Exception exception) when (
			exception is DbException or DbUpdateException or InvalidOperationException
				or ArgumentException or IOException or FormatException)
		{
			Console.Error.WriteLine(exception.GetBaseException().Message);
			return 1;
		}
		finally
		{
			Console.CancelKeyPress -= cancelHandler;
		}
	}

	/// <summary>Разбирает аргументы операции и выводит результат.</summary>
	private static async Task<int> ExecuteAsync(
		IGameRepository repository, string[] command, CancellationToken cancellationToken)
	{
		switch (command)
		{
			case ["list"]:
				IReadOnlyList<Game> games = await repository.ListAsync(cancellationToken);
				if (games.Count == 0)
				{
					Console.WriteLine("Каталог пуст.");
				}

				foreach (Game game in games)
				{
					PrintGame(game);
				}

				return 0;
			case ["get", var rawId] when TryReadId(rawId, out int id):
				Game? result = await repository.GetAsync(id, cancellationToken);
				if (result is null)
				{
					return PrintMissing(id);
				}

				PrintGame(result);
				return 0;
			case ["add", var name, var dailyRate] when TryReadGame(name, dailyRate, true, out GameInput input):
				int createdId = await repository.CreateAsync(input, cancellationToken);
				Console.WriteLine($"Создана игра №{createdId}.");
				return 0;
			case ["update", var rawId, var name, var dailyRate, var rawAvailability]
				when TryReadId(rawId, out int id)
					&& bool.TryParse(rawAvailability, out bool isAvailable)
					&& TryReadGame(name, dailyRate, isAvailable, out GameInput input):
				if (!await repository.UpdateAsync(id, input, cancellationToken))
				{
					return PrintMissing(id);
				}

				Console.WriteLine($"Игра №{id} обновлена.");
				return 0;
			case ["delete", var rawId] when TryReadId(rawId, out int id):
				if (!await repository.DeleteAsync(id, cancellationToken))
				{
					return PrintMissing(id);
				}

				Console.WriteLine($"Игра №{id} удалена.");
				return 0;
			default:
				PrintUsage();
				return 2;
		}
	}

	/// <summary>Проверяет целочисленный положительный идентификатор.</summary>
	private static bool TryReadId(string value, out int id)
	{
		return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out id) && id > 0;
	}

	/// <summary>Проверяет название и тариф в пределах типов SQL Server.</summary>
	private static bool TryReadGame(string name, string dailyRate, bool availability, out GameInput input)
	{
		string trimmedName = name.Trim();
		bool validRate = decimal.TryParse(
			dailyRate, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal rate);

		input = new GameInput(trimmedName, rate, availability);
		return trimmedName.Length is > 0 and <= 150
			&& validRate
			&& rate is > 0m and <= 99_999_999.99m
			&& decimal.Round(rate, 2) == rate;
	}

	/// <summary>Выводит свойства одной игры.</summary>
	private static void PrintGame(Game game)
	{
		string status = game.IsAvailable ? "доступна" : "недоступна";
		Console.WriteLine($"#{game.Id} {game.Name} | {game.DailyRate:F2} в сутки | {status} | {game.AddedAt:u}");
	}

	/// <summary>Выводит сообщение об отсутствующей игре и возвращает код ошибки.</summary>
	private static int PrintMissing(int id)
	{
		Console.Error.WriteLine($"Игра №{id} не найдена.");
		return 3;
	}

	/// <summary>Выводит синтаксис всех команд.</summary>
	private static void PrintUsage()
	{
		Console.WriteLine("""
			Использование: dotnet run -- <ado|ef> <команда>
			  list
			  get <ID>
			  add <название> <тариф>
			  update <ID> <название> <тариф> <true|false>
			  delete <ID>
			Тариф положительный, с точкой и максимум двумя знаками после неё.
			""");
	}
}
