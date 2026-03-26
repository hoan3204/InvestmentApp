using InvestmentApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InvestmentApp.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Investment> Investments { get; set; }
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Portfolio> Portfolios { get; set; }
    public DbSet<Watchlist> Watchlists { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Portfolio>()
            .HasOne(p => p.Investment)
            .WithMany()
            .HasForeignKey(p => p.InvestmentId);
        builder.Entity<Watchlist>()
            .HasOne(w => w.Investment)
            .WithMany()
            .HasForeignKey(w => w.InvsetmentId);
    }
}
