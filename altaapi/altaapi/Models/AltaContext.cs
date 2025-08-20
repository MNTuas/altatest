using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace altaapi.Models;

public partial class AltaContext : DbContext
{
    public AltaContext()
    {
    }

    public AltaContext(DbContextOptions<AltaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserPlay> UserPlays { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=alta;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Games__3214EC07E8360482");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC0782DAF45A");
        });

        modelBuilder.Entity<UserPlay>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserPlay__3214EC0725107790");

            entity.HasOne(d => d.Game).WithMany(p => p.UserPlays)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserPlay_Game");

            entity.HasOne(d => d.User).WithMany(p => p.UserPlays)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserPlay_User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
