using Microsoft.EntityFrameworkCore;
using MusicShelfMini.Data.Entities;

namespace MusicShelfMini.Data;

public class MusicShelfDbContext : DbContext
{
    public MusicShelfDbContext(DbContextOptions<MusicShelfDbContext> options)
        : base(options)
    {
    }

    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<RecordLabel> RecordLabels => Set<RecordLabel>();
    public DbSet<Format> Formats => Set<Format>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>(e =>
        {
            e.HasKey(c => c.CountryId);
            e.Property(c => c.Name).IsRequired().HasMaxLength(80);
        });

        modelBuilder.Entity<Artist>(e =>
        {
            e.HasKey(a => a.ArtistId);
            e.Property(a => a.Name).IsRequired().HasMaxLength(100);

            e.HasOne(a => a.Country)
             .WithMany(c => c.Artists)
             .HasForeignKey(a => a.CountryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Genre>(e =>
        {
            e.HasKey(g => g.GenreId);
            e.Property(g => g.Name).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<RecordLabel>(e =>
        {
            e.HasKey(r => r.RecordLabelId);
            e.Property(r => r.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Format>(e =>
        {
            e.HasKey(f => f.FormatId);
            e.Property(f => f.Name).IsRequired().HasMaxLength(30);
        });

        modelBuilder.Entity<Album>(e =>
        {
            e.HasKey(a => a.AlbumId);
            e.Property(a => a.Title).IsRequired().HasMaxLength(150);

            e.HasOne(a => a.Artist)
             .WithMany(ar => ar.Albums)
             .HasForeignKey(a => a.ArtistId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(a => a.Genre)
             .WithMany(g => g.Albums)
             .HasForeignKey(a => a.GenreId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(a => a.RecordLabel)
             .WithMany(r => r.Albums)
             .HasForeignKey(a => a.RecordLabelId)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(a => a.Format)
             .WithMany(f => f.Albums)
             .HasForeignKey(a => a.FormatId)
             .OnDelete(DeleteBehavior.SetNull);

            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Albums_TrackCount_Positive", "[TrackCount] > 0");
                t.HasCheckConstraint("CK_Albums_Year_Range", "[Year] >= 1900 AND [Year] <= 2100");
            });
        });

        modelBuilder.Entity<Review>(e =>
        {
            e.HasKey(r => r.ReviewId);
            e.Property(r => r.AuthorName).IsRequired().HasMaxLength(60);
            e.Property(r => r.Comment).HasMaxLength(500);

            e.HasOne(r => r.Album)
             .WithMany(a => a.Reviews)
             .HasForeignKey(r => r.AlbumId)
             .OnDelete(DeleteBehavior.Cascade);

            e.ToTable(t => t.HasCheckConstraint("CK_Reviews_Rating_Range", "[Rating] BETWEEN 1 AND 5"));
        });

        modelBuilder.Entity<Country>().HasData(
    new Country { CountryId = 1, Name = "USA" },
    new Country { CountryId = 2, Name = "United Kingdom" },
    new Country { CountryId = 3, Name = "Canada" });

        modelBuilder.Entity<Artist>().HasData(
            new Artist { ArtistId = 1, Name = "Michael Jackson", CountryId = 1 },
            new Artist { ArtistId = 2, Name = "Pink Floyd", CountryId = 2 },
            new Artist { ArtistId = 3, Name = "Nirvana", CountryId = 1 },
            new Artist { ArtistId = 4, Name = "Radiohead", CountryId = 2 },
            new Artist { ArtistId = 5, Name = "The Weeknd", CountryId = 3 });

        modelBuilder.Entity<Genre>().HasData(
            new Genre { GenreId = 1, Name = "Pop" },
            new Genre { GenreId = 2, Name = "Rock" },
            new Genre { GenreId = 3, Name = "Grunge" },
            new Genre { GenreId = 4, Name = "Alternative" },
            new Genre { GenreId = 5, Name = "R&B" });

        modelBuilder.Entity<RecordLabel>().HasData(
            new RecordLabel { RecordLabelId = 1, Name = "Epic Records" },
            new RecordLabel { RecordLabelId = 2, Name = "Harvest Records" },
            new RecordLabel { RecordLabelId = 3, Name = "DGC Records" },
            new RecordLabel { RecordLabelId = 4, Name = "Parlophone" },
            new RecordLabel { RecordLabelId = 5, Name = "XO" });

        modelBuilder.Entity<Format>().HasData(
            new Format { FormatId = 1, Name = "CD" },
            new Format { FormatId = 2, Name = "Vinyl" },
            new Format { FormatId = 3, Name = "Digital" });

        modelBuilder.Entity<Album>().HasData(
            new Album { AlbumId = 1, Title = "Thriller", ArtistId = 1, GenreId = 1, RecordLabelId = 1, FormatId = 2, Year = 1982, TrackCount = 9 },
            new Album { AlbumId = 2, Title = "The Dark Side of the Moon", ArtistId = 2, GenreId = 2, RecordLabelId = 2, FormatId = 2, Year = 1973, TrackCount = 10 },
            new Album { AlbumId = 3, Title = "Nevermind", ArtistId = 3, GenreId = 3, RecordLabelId = 3, FormatId = 1, Year = 1991, TrackCount = 12 },
            new Album { AlbumId = 4, Title = "OK Computer", ArtistId = 4, GenreId = 4, RecordLabelId = 4, FormatId = 1, Year = 1997, TrackCount = 12 },
            new Album { AlbumId = 5, Title = "After Hours", ArtistId = 5, GenreId = 5, RecordLabelId = 5, FormatId = 3, Year = 2020, TrackCount = 14 });
    }
}