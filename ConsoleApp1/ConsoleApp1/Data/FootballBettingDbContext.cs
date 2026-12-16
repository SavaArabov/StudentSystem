using FootballBetting.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Data
{
    public class FootballBettingDbContext : DbContext
    {
        public FootballBettingDbContext()
        {

        }
        public FootballBettingDbContext(DbContextOptions<FootballBettingDbContext> options)
            : base(options)
        {

        }

        public DbSet<Team> Teams { get; set; }

        public DbSet<Color> Colors { get; set; }

        public DbSet<Town> Towns { get; set; }

        public DbSet<Country> Countries { get; set; }

        public DbSet<Player> Players { get; set; }

        public DbSet<Position> Positions { get; set; }

        public DbSet<PlayerStatistic> PlayersStatistics { get; set; }

        public DbSet<Game> Games { get; set; }

        public DbSet<Bet> Bets { get; set; }

        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=localhost,1433;Persist Security Info=True;Database=FootballBetting;User ID=sa;Password=Strong!Password123;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=0");
            }
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {

            builder.Entity<PlayerStatistic>()
          .HasKey(ps => new
          {
              ps.GameId,
              ps.PlayerId
          });

            builder.Entity<PlayerStatistic>()
                .HasOne(ps => ps.Game)
                .WithMany(g => g.PlayerStatistics)
                .HasForeignKey(ps => ps.GameId);

            builder.Entity<PlayerStatistic>()
                .HasOne(ps => ps.Player)
                .WithMany(p => p.PlayersStatistics)
                .HasForeignKey(ps => ps.PlayerId);

            builder.Entity<Team>()
                .HasOne(t => t.TeamColor)
                .WithMany(c => c.PrimaryKitTeams)
                .HasForeignKey(t => t.TeamColorId);

            builder.Entity<Team>()
                .HasOne(t => t.SecondColor)
                .WithMany(c => c.SecondaryKitTeams)
                .HasForeignKey(t => t.SecondColorId);

            builder.Entity<Game>()
                .HasOne(g => g.HomeTeam)
                .WithMany(t => t.HomeGames)
                .HasForeignKey(g => g.HomeTeamId);

            builder.Entity<Game>()
                .HasOne(g => g.AwayTeam)
                .WithMany(t => t.AwayGames)
                .HasForeignKey(g => g.AwayTeamId);
        }
    }
}