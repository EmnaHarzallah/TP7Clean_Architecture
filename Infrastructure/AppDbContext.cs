using Microsoft.EntityFrameworkCore;
using TP7CleanArch.Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace TP7CleanArch.Infrastructure
{
    public class AppDbContext : DbContext
    {
        // Constructeur qui prend les options (connexion à la DB)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSets pour chaque entité
        public DbSet<Film> Films { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Avis> Avis { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Avis>()
                .HasOne(a => a.Film)
                .WithMany(f => f.Avis)
                .HasForeignKey(a => a.FilmId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Avis>()
                .HasOne(a => a.Client)
                .WithMany(c => c.Avis)
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
