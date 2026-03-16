using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CourierTrackingSystem.Models;

public partial class CourierTrackingDbContext : DbContext
{
    public CourierTrackingDbContext()
    {
    }

    public CourierTrackingDbContext(DbContextOptions<CourierTrackingDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Parcel> Parcels { get; set; }

    public virtual DbSet<ParcelStatusUpdate> ParcelStatusUpdates { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }


    public virtual DbSet<VwParcelLatestStatus> VwParcelLatestStatuses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Use the connection string from configuration (e.g., appsettings.json)
            optionsBuilder.UseSqlServer("Name=ConnectionStrings:CourierTrackingDB");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__20CF2E124C858B9C");

            entity.Property(e => e.Subject).HasMaxLength(255);
            entity.Property(e => e.ToEmail).HasMaxLength(255);

            entity.HasOne(d => d.Parcel).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.ParcelId)
                .HasConstraintName("FK__Notificat__Parce__48CFD27E");
        });

        modelBuilder.Entity<Parcel>(entity =>
        {
            entity.HasKey(e => e.ParcelId).HasName("PK__Parcels__B5F2167BA7C301C5");

            entity.HasIndex(e => e.TrackingNumber, "UQ__Parcels__784DB3D9B098F654").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.CurrentStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Pending Pickup");
            entity.Property(e => e.ReceiverAddress).HasMaxLength(255);
            entity.Property(e => e.ReceiverEmail).HasMaxLength(255);
            entity.Property(e => e.ReceiverName).HasMaxLength(200);
            entity.Property(e => e.SenderAddress).HasMaxLength(255);
            entity.Property(e => e.SenderName).HasMaxLength(200);
            entity.Property(e => e.TrackingNumber).HasMaxLength(50);
            entity.Property(e => e.Weight).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<ParcelStatusUpdate>(entity =>
        {
            entity.HasKey(e => e.UpdateId).HasName("PK__ParcelSt__7A0CF3C5AE1B7710");

            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Parcel).WithMany(p => p.ParcelStatusUpdates)
                .HasForeignKey(d => d.ParcelId)
                .HasConstraintName("FK__ParcelSta__Parce__440B1D61");

            entity.HasOne(d => d.UpdatedByStaff).WithMany(p => p.ParcelStatusUpdates)
                .HasForeignKey(d => d.UpdatedByStaffId)
                .HasConstraintName("FK__ParcelSta__Updat__45F365D3");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1AAA63FFFE");

            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.StaffId).HasName("PK__Staff__96D4AB1704A3E1AE");

            entity.HasIndex(e => e.Email, "UQ__Staff__A9D1053499B571E5").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);

            entity.HasOne(d => d.Role).WithMany(p => p.Staff)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Staff__RoleId__3A81B327");
        });

        modelBuilder.Entity<VwParcelLatestStatus>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ParcelLatestStatus");

            entity.Property(e => e.CurrentStatus).HasMaxLength(50);
            entity.Property(e => e.LastStatus).HasMaxLength(50);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.TrackingNumber).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
