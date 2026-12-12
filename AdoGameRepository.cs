using System.Data;
using Microsoft.Data.SqlClient;

namespace Practice.BoardGameRental;

/// <summary>Выполняет параметризованные команды SQL через ADO.NET.</summary>
internal sealed class AdoGameRepository(string connectionString) : IGameRepository
{
	/// <inheritdoc />
	public async Task<int> CreateAsync(GameInput input, CancellationToken cancellationToken)
	{
		await using var connection = new SqlConnection(connectionString);
		await using SqlCommand command = connection.CreateCommand();
		command.CommandText = """
			INSERT dbo.Game (Name, DailyRate, IsAvailable)
			OUTPUT inserted.GameId
			VALUES (@Name, @DailyRate, @IsAvailable);
			""";

		AddGameParameters(command, input);
		await connection.OpenAsync(cancellationToken);
		object? result = await command.ExecuteScalarAsync(cancellationToken);
		return result is int id
			? id
			: throw new DataException("SQL Server не вернул идентификатор добавленной игры.");
	}

	/// <inheritdoc />
	public async Task<Game?> GetAsync(int id, CancellationToken cancellationToken)
	{
		IReadOnlyList<Game> games = await ReadAsync(id, cancellationToken);
		return games.SingleOrDefault();
	}

	/// <inheritdoc />
	public Task<IReadOnlyList<Game>> ListAsync(CancellationToken cancellationToken)
	{
		return ReadAsync(id: null, cancellationToken);
	}

	/// <inheritdoc />
	public async Task<bool> UpdateAsync(int id, GameInput input, CancellationToken cancellationToken)
	{
		await using var connection = new SqlConnection(connectionString);
		await using SqlCommand command = connection.CreateCommand();
		command.CommandText = """
			UPDATE dbo.Game
			SET Name = @Name, DailyRate = @DailyRate, IsAvailable = @IsAvailable
			WHERE GameId = @GameId;
			SELECT @@ROWCOUNT;
			""";

		command.Parameters.Add("@GameId", SqlDbType.Int).Value = id;
		AddGameParameters(command, input);
		await connection.OpenAsync(cancellationToken);
		return await command.ExecuteScalarAsync(cancellationToken) is int changedRows && changedRows > 0;
	}

	/// <inheritdoc />
	public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
	{
		await using var connection = new SqlConnection(connectionString);
		await using SqlCommand command = connection.CreateCommand();
		command.CommandText = """
			DELETE FROM dbo.Game WHERE GameId = @GameId;
			SELECT @@ROWCOUNT;
			""";

		command.Parameters.Add("@GameId", SqlDbType.Int).Value = id;
		await connection.OpenAsync(cancellationToken);
		return await command.ExecuteScalarAsync(cancellationToken) is int changedRows && changedRows > 0;
	}

	/// <summary>Читает все игры или одну строку по идентификатору.</summary>
	private async Task<IReadOnlyList<Game>> ReadAsync(int? id, CancellationToken cancellationToken)
	{
		await using var connection = new SqlConnection(connectionString);
		await using SqlCommand command = connection.CreateCommand();

		if (id is int gameId)
		{
			command.CommandText = """
				SELECT GameId, Name, DailyRate, AddedAt, IsAvailable
				FROM dbo.Game
				WHERE GameId = @GameId;
				""";
			command.Parameters.Add("@GameId", SqlDbType.Int).Value = gameId;
		}
		else
		{
			command.CommandText = """
				SELECT GameId, Name, DailyRate, AddedAt, IsAvailable
				FROM dbo.Game
				ORDER BY GameId;
				""";
		}

		var games = new List<Game>();
		await connection.OpenAsync(cancellationToken);
		await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

		while (await reader.ReadAsync(cancellationToken))
		{
			games.Add(new Game
			{
				Id = reader.GetInt32(0),
				Name = reader.GetString(1),
				DailyRate = reader.GetDecimal(2),
				AddedAt = reader.GetDateTime(3),
				IsAvailable = reader.GetBoolean(4)
			});
		}

		return games;
	}

	/// <summary>Передаёт поля игры в SQL с типами из схемы базы.</summary>
	private static void AddGameParameters(SqlCommand command, GameInput input)
	{
		command.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = input.Name;
		SqlParameter dailyRateParameter = command.Parameters.Add("@DailyRate", SqlDbType.Decimal);
		dailyRateParameter.Precision = 10;
		dailyRateParameter.Scale = 2;
		dailyRateParameter.Value = input.DailyRate;
		command.Parameters.Add("@IsAvailable", SqlDbType.Bit).Value = input.IsAvailable;
	}
}
