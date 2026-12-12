using Microsoft.EntityFrameworkCore;

namespace Practice.BoardGameRental;

/// <summary>Отображает игровые записи на таблицу SQL Server.</summary>
internal sealed class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
{
	/// <summary>Таблица игр.</summary>
	public DbSet<Game> Games => Set<Game>();

	/// <inheritdoc />
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		var game = modelBuilder.Entity<Game>();
		game.ToTable("Game", "dbo");
		game.HasKey(item => item.Id);
		game.Property(item => item.Id).HasColumnName("GameId").UseIdentityColumn();
		game.Property(item => item.Name).HasMaxLength(150).IsRequired();
		game.Property(item => item.DailyRate).HasPrecision(10, 2);
		game.Property(item => item.AddedAt).HasPrecision(0).HasDefaultValueSql("SYSUTCDATETIME()");
	}
}
