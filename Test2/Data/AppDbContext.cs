namespace Test2.Data;
using Test2.Entities;
using Microsoft.EntityFrameworkCore;
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Ticket> Tickets { get; set; } = null!;
        public DbSet<Hall> Halls { get; set; } = null!;
        public DbSet<Screening> Screenings { get; set; } = null!;
        public DbSet<Movie> Movies { get; set; } = null!;
        
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>().HasKey(c => c.CustomerId);
            modelBuilder.Entity<Screening>().HasKey(o => o.ScreeningId);
            modelBuilder.Entity<Hall>().HasKey(p => p.HallId);
            modelBuilder.Entity<Movie>().HasKey(s => s.MovieId);
            modelBuilder.Entity<Ticket>()
                .HasKey(po => new { po.ScreeningId, po.CustomerId });
        }
    }
