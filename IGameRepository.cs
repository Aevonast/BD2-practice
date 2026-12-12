namespace Practice.BoardGameRental;

/// <summary>Предоставляет операции CRUD для каталога проката.</summary>
internal interface IGameRepository
{
	/// <summary>Сохраняет новую игру и возвращает её идентификатор.</summary>
	Task<int> CreateAsync(GameInput input, CancellationToken cancellationToken);

	/// <summary>Возвращает игру по идентификатору.</summary>
	Task<Game?> GetAsync(int id, CancellationToken cancellationToken);

	/// <summary>Возвращает все игры по возрастанию идентификатора.</summary>
	Task<IReadOnlyList<Game>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Сохраняет изменения, если игра существует.</summary>
	Task<bool> UpdateAsync(int id, GameInput input, CancellationToken cancellationToken);

	/// <summary>Удаляет игру по идентификатору, если игра существует.</summary>
	Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
