
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Food> Foods { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderDetail> OrderDetails { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Food>(entity =>
        {
            entity.HasKey(e => e.Fid)
                .HasName("PK__Food__D9908D64AC2F270F");

            entity.ToTable("Food");

            entity.Property(e => e.Fid)
                .HasColumnName("fid");

            entity.Property(e => e.Description)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("description");

            entity.Property(e => e.Image)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("image");

            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("name");

            entity.Property(e => e.Price)
                .HasColumnType("decimal(7, 2)")
                .HasColumnName("price");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Oid)
                .HasName("PK__Orders__C2FFCF13C34A70DF");

            entity.Property(e => e.Oid)
                .HasColumnName("oid");

            entity.Property(e => e.Deldate)
                .HasColumnType("datetime")
                .HasColumnName("deldate");

            entity.Property(e => e.Odate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("odate");

            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("total_amount");

            entity.Property(e => e.Uid)
                .HasColumnName("uid");

            entity.HasOne(d => d.UidNavigation)
                .WithMany(p => p.Orders)
                .HasForeignKey(d => d.Uid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Orders_Users");
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(e => new { e.Oid, e.Fid });

            entity.Property(e => e.Oid)
                .HasColumnName("oid");

            entity.Property(e => e.Fid)
                .HasColumnName("fid");

            entity.Property(e => e.Quantity)
                .HasColumnName("quantity");

            entity.HasOne(d => d.FidNavigation)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.Fid)
                .HasConstraintName("FK_OrderDetails_Food");

            entity.HasOne(d => d.OidNavigation)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.Oid)
                .HasConstraintName("FK_OrderDetails_Orders");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Uid)
                .HasName("PK__Users__DD701264ADD7BC0B");

            entity.Property(e => e.Uid)
                .HasColumnName("uid");

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");

            entity.Property(e => e.Mobile)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("mobile");

            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("name");

            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("password");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
