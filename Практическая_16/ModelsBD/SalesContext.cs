using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Практическая_16.ModelsBD;

public partial class SalesContext : DbContext
{
    public SalesContext()
    {
    }

    public SalesContext(DbContextOptions<SalesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAB17-07\\SQLEXPRESS; Database=Sales; User=ИСП-31; Password=1234567890; Encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BatchNumber)
                .HasMaxLength(50)
                .HasColumnName("batch_number");
            entity.Property(e => e.BatchSize)
                .HasMaxLength(50)
                .HasColumnName("batch_size");
            entity.Property(e => e.BuyerCompanyName)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("buyer_company_name");
            entity.Property(e => e.DateOfReceipt).HasColumnName("date_of_receipt");
            entity.Property(e => e.DateOfSale).HasColumnName("date_of_sale");
            entity.Property(e => e.Price).HasColumnType("money");
            entity.Property(e => e.ProductName)
                .HasMaxLength(50)
                .HasColumnName("Product_name");
            entity.Property(e => e.SizeOfTheBatchSold)
                .HasMaxLength(50)
                .HasColumnName("size_of_the_batch_sold");
            entity.Property(e => e.UnitPrice)
                .HasColumnType("money")
                .HasColumnName("unit_price");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
