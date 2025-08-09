using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TestProject.Data.Entity;

namespace TestProject.Data.Context;

public partial class DtmsContext : DbContext
{
    public DtmsContext()
    {
    }

    public DtmsContext(DbContextOptions<DtmsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<DocumentAssignment> DocumentAssignments { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-AJHF08S\\SQLEXPRESS;Database=DTMS;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Document__3214EC07B12E8E65");

            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DocumentNo).HasMaxLength(100);
            entity.Property(e => e.FromOrganization).HasMaxLength(100);
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(100);
            entity.Property(e => e.ToOrganization)
                .HasMaxLength(100)
                .HasDefaultValueSql("(getutcdate())");
        });

        modelBuilder.Entity<DocumentAssignment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Document__3214EC07EFA36FE7");

            entity.Property(e => e.AssignedOn)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.ModifedOn).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Document).WithMany(p => p.DocumentAssignments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DocumentAssignments_DocumentAssignments");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
