using Microsoft.EntityFrameworkCore;
using PersonalTradingBot.Domain.Entities;

namespace PersonalTradingBot.Infrastructure.Persistence;

public class TradingDbContext : DbContext
{
    public TradingDbContext(DbContextOptions<TradingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Instrument> Instruments => Set<Instrument>();

    public DbSet<PriceBar> PriceBars => Set<PriceBar>();

    public DbSet<Position> Positions => Set<Position>();

    public DbSet<TradingAccount> TradingAccounts => Set<TradingAccount>();

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Instrument>(entity =>
        {
            entity.ToTable("instruments");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Symbol)
                .IsRequired()
                .HasMaxLength(32);

            entity.HasIndex(x => x.Symbol)
                .IsUnique();

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Exchange)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.Currency)
                .IsRequired()
                .HasMaxLength(3);

            entity.Property(x => x.IsActive)
                .IsRequired();
        });

        modelBuilder.Entity<PriceBar>(entity =>
        {
            entity.ToTable("price_bars");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Date)
                .HasColumnType("date");

            entity.Property(x => x.Open)
                .HasPrecision(20, 8);

            entity.Property(x => x.High)
                .HasPrecision(20, 8);

            entity.Property(x => x.Low)
                .HasPrecision(20, 8);

            entity.Property(x => x.Close)
                .HasPrecision(20, 8);

            entity.Property(x => x.AdjustedClose)
                .HasPrecision(20, 8);

            entity.HasIndex(x => new { x.InstrumentId, x.Date })
                .IsUnique();

            entity.HasOne<Instrument>()
                .WithMany()
                .HasForeignKey(x => x.InstrumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.ToTable("positions");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Quantity)
                .HasPrecision(20, 8);

            entity.Property(x => x.EntryPrice)
                .HasPrecision(20, 8);

            entity.Property(x => x.PurchaseDate)
                .HasColumnType("date");

            entity.Property(x => x.Fees)
                .HasPrecision(20, 8);

            entity.HasIndex(x => new { x.InstrumentId, x.PurchaseDate });

            entity.HasOne<Instrument>()
                .WithMany()
                .HasForeignKey(x => x.InstrumentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TradingAccount>(entity =>
        {
            entity.ToTable("trading_accounts");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.Currency)
                .IsRequired()
                .HasMaxLength(3);

            entity.Property(x => x.InitialCapital)
                .HasPrecision(20, 8);

            entity.Property(x => x.CashBalance)
                .HasPrecision(20, 8);

            entity.Property(x => x.CreatedAt)
                .IsRequired();
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("transactions");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Type)
                .IsRequired();

            entity.Property(x => x.Quantity)
                .HasPrecision(20, 8);

            entity.Property(x => x.Price)
                .HasPrecision(20, 8);

            entity.Property(x => x.Fees)
                .HasPrecision(20, 8);

            entity.Property(x => x.ExecutedAt)
                .IsRequired();

            entity.Property(x => x.RealizedProfitLoss).HasPrecision(20, 8);

            entity.HasOne<Instrument>()
                .WithMany()
                .HasForeignKey(x => x.InstrumentId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}