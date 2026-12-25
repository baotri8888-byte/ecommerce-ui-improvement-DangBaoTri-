using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _89244020115_DangBaoTri.Models;

namespace _89244020115_DangBaoTri.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    public DbSet<HoaDon> HoaDons { get; set; }
    public DbSet<ShippingDetail> ShippingDetails { get; set; }
    public DbSet<MovieGenre> MovieGenres { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<MovieGenre>().HasKey(x => new { x.MovieID, x.GenreID });

        builder.Entity<MovieGenre>()
            .HasOne(x => x.Movie)
            .WithMany(m => m.MovieGenres)
            .HasForeignKey(x => x.MovieID);

        builder.Entity<MovieGenre>()
            .HasOne(x => x.Genre)
            .WithMany(g => g.MovieGenres)
            .HasForeignKey(x => x.GenreID);
    }
}