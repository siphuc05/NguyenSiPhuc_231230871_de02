using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace NSP_231230871_de02.Models;

public partial class NguyenSiPhuc231230871De02Context : DbContext
{
    public NguyenSiPhuc231230871De02Context()
    {
    }

    public NguyenSiPhuc231230871De02Context(DbContextOptions<NguyenSiPhuc231230871De02Context> options)
        : base(options)
    {
    }

    public virtual DbSet<NspCatalog> NspCatalogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=MSI;Database=NguyenSiPhuc_231230871_de02;uid=sa;pwd=262005; MultipleActiveResultSets=True; TrustServerCertificate=True ");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NspCatalog>(entity =>
        {
            entity.HasKey(e => e.NspId).HasName("PK__NspCatal__CBB4D53B8244E936");

            entity.ToTable("NspCatalog");

            entity.Property(e => e.NspId).ValueGeneratedNever();
            entity.Property(e => e.NspCateName).HasMaxLength(50);
            entity.Property(e => e.NspPicture).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
