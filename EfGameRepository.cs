using Microsoft.EntityFrameworkCore;

namespace Practice.BoardGameRental;

/// <summary>Выполняет операции каталога через Entity Framework Core.</summary>
internal sealed class EfGameRepository(GameDbContext context) : IGameRepository
{
	/// <inheritdoc />
	public async Task<int> CreateAsync(GameInput input, CancellationToken cancellationToken)
	{
		var game = new Game
		{
			Name = input.Name,
			DailyRate = input.DailyRate,
			IsAvailable = input.IsAvailable
		};

		context.Games.Add(game);
		await context.SaveChangesAsync(cancellationToken);
		return game.Id;
	}

	/// <inheritdoc />
	public Task<Game?> GetAsync(int id, CancellationToken cancellationToken)
	{
		return context.Games.AsNoTracking().SingleOrDefaultAsync(game => game.Id == id, cancellationToken);
	}

	/// <inheritdoc />
	public async Task<IReadOnlyList<Game>> ListAsync(CancellationToken cancellationToken)
	{
		return await context.Games.AsNoTracking().OrderBy(game => game.Id).ToListAsync(cancellationToken);
	}

	/// <inheritdoc />
	public async Task<bool> UpdateAsync(int id, GameInput input, CancellationToken cancellationToken)
	{
		int changedRows = await context.Games.Where(game => game.Id == id)
			.ExecuteUpdateAsync(
				game => game.SetProperty(item => item.Name, input.Name)
					.SetProperty(item => item.DailyRate, input.DailyRate)
					.SetProperty(item => item.IsAvailable, input.IsAvailable),
				cancellationToken);

		return changedRows > 0;
	}

	/// <inheritdoc />
	public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
	{
		int changedRows = await context.Games.Where(game => game.Id == id)
			.ExecuteDeleteAsync(cancellationToken);
		return changedRows > 0;
	}
}
