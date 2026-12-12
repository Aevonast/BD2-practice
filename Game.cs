namespace Practice.BoardGameRental;

/// <summary>Игра, которую можно сдавать в прокат.</summary>
internal sealed class Game
{
	/// <summary>Идентификатор записи.</summary>
	public int Id { get; set; }

	/// <summary>Название игры.</summary>
	public required string Name { get; set; }

	/// <summary>Стоимость суток проката.</summary>
	public decimal DailyRate { get; set; }

	/// <summary>Дата добавления записи в UTC.</summary>
	public DateTime AddedAt { get; set; }

	/// <summary>Признак доступности для проката.</summary>
	public bool IsAvailable { get; set; } = true;
}

/// <summary>Данные для создания или изменения записи об игре.</summary>
internal sealed record GameInput(string Name, decimal DailyRate, bool IsAvailable);
