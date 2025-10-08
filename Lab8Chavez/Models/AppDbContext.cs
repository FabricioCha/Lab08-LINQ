using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Lab8Chavez.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<client> clients { get; set; }

    public virtual DbSet<order> orders { get; set; }

    public virtual DbSet<orderdetail> orderdetails { get; set; }

    public virtual DbSet<product> products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<client>(entity =>
        {
            entity.HasKey(e => e.clientid).HasName("clients_pkey");

            entity.Property(e => e.email).HasMaxLength(100);
            entity.Property(e => e.name).HasMaxLength(100);
        });

        modelBuilder.Entity<order>(entity =>
        {
            entity.HasKey(e => e.orderid).HasName("orders_pkey");

            entity.Property(e => e.orderdate).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.client).WithMany(p => p.orders)
                .HasForeignKey(d => d.clientid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orders_clientid_fkey");
        });

        modelBuilder.Entity<orderdetail>(entity =>
        {
            entity.HasKey(e => e.orderdetailid).HasName("orderdetails_pkey");

            entity.HasOne(d => d.order).WithMany(p => p.orderdetails)
                .HasForeignKey(d => d.orderid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orderdetails_orderid_fkey");

            entity.HasOne(d => d.product).WithMany(p => p.orderdetails)
                .HasForeignKey(d => d.productid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orderdetails_productid_fkey");
        });

        modelBuilder.Entity<product>(entity =>
        {
            entity.HasKey(e => e.productid).HasName("products_pkey");

            entity.Property(e => e.description).HasMaxLength(100);
            entity.Property(e => e.name).HasMaxLength(100);
            entity.Property(e => e.price).HasPrecision(10, 2);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
