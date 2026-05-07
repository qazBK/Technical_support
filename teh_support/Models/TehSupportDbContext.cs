using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using teh_support.Models;

namespace teh_support;

public partial class TehSupportDbContext : DbContext
{
    public TehSupportDbContext()
    {
    }

    public TehSupportDbContext(DbContextOptions<TehSupportDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DeviceModel> DeviceModels { get; set; }

    public virtual DbSet<DeviceProperty> DeviceProperties { get; set; }

    public virtual DbSet<DeviceType> DeviceTypes { get; set; }

    public virtual DbSet<Priority> Priorities { get; set; }

    public virtual DbSet<RequestAssignment> RequestAssignments { get; set; }

    public virtual DbSet<RequestComment> RequestComments { get; set; }

    public virtual DbSet<RequestStatus> RequestStatuses { get; set; }

    public virtual DbSet<RequestStatusHistory> RequestStatusHistories { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<ServiceRequest> ServiceRequests { get; set; }

    public virtual DbSet<ServiceType> ServiceTypes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserDevice> UserDevices { get; set; }

    public virtual DbSet<VCurrentAssignment> VCurrentAssignments { get; set; }

    public virtual DbSet<VDeviceFull> VDeviceFulls { get; set; }

    public virtual DbSet<WindowsVersion> WindowsVersions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=teh_support_db;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DeviceModel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_device_models");

            entity.ToTable("device_models");

            entity.HasIndex(e => new { e.Manufacturer, e.ModelName }, "uq_device_models_model").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DeviceTypeId).HasColumnName("device_type_id");
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(100)
                .HasColumnName("manufacturer");
            entity.Property(e => e.ModelName)
                .HasMaxLength(255)
                .HasColumnName("model_name");

            entity.HasOne(d => d.DeviceType).WithMany(p => p.DeviceModels)
                .HasForeignKey(d => d.DeviceTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_device_models_device_type_id");
        });

        modelBuilder.Entity<DeviceProperty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_device_properties");

            entity.ToTable("device_properties");

            entity.HasIndex(e => new { e.DeviceId, e.PropertyName }, "uq_device_properties_device_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.PropertyName)
                .HasMaxLength(100)
                .HasColumnName("property_name");
            entity.Property(e => e.PropertyValue).HasColumnName("property_value");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Device).WithMany(p => p.DeviceProperties)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("fk_device_properties_device_id");
        });

        modelBuilder.Entity<DeviceType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_device_types");

            entity.ToTable("device_types");

            entity.HasIndex(e => e.Name, "uq_device_types_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_priorities");

            entity.ToTable("priorities");

            entity.HasIndex(e => e.Name, "uq_priorities_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<RequestAssignment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_request_assignments");

            entity.ToTable("request_assignments");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AssignedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("assigned_at");
            entity.Property(e => e.AssignmentNote).HasColumnName("assignment_note");
            entity.Property(e => e.EngineerId).HasColumnName("engineer_id");
            entity.Property(e => e.FinishedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("finished_at");
            entity.Property(e => e.IsCurrent)
                .HasDefaultValue(true)
                .HasColumnName("is_current");
            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.StartedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("started_at");

            entity.HasOne(d => d.Engineer).WithMany(p => p.RequestAssignments)
                .HasForeignKey(d => d.EngineerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_request_assignments_engineer_id");

            entity.HasOne(d => d.Request).WithMany(p => p.RequestAssignments)
                .HasForeignKey(d => d.RequestId)
                .HasConstraintName("fk_request_assignments_request_id");
        });

        modelBuilder.Entity<RequestComment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_request_comments");

            entity.ToTable("request_comments");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CommentText).HasColumnName("comment_text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.IsInternal)
                .HasDefaultValue(false)
                .HasColumnName("is_internal");
            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Request).WithMany(p => p.RequestComments)
                .HasForeignKey(d => d.RequestId)
                .HasConstraintName("fk_request_comments_request_id");

            entity.HasOne(d => d.User).WithMany(p => p.RequestComments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_request_comments_user_id");
        });

        modelBuilder.Entity<RequestStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_request_statuses");

            entity.ToTable("request_statuses");

            entity.HasIndex(e => e.Name, "uq_request_statuses_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsFinal)
                .HasDefaultValue(false)
                .HasColumnName("is_final");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");
        });

        modelBuilder.Entity<RequestStatusHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_request_status_history");

            entity.ToTable("request_status_history");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangeReason).HasColumnName("change_reason");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("changed_at");
            entity.Property(e => e.ChangedBy).HasColumnName("changed_by");
            entity.Property(e => e.NewStatusId).HasColumnName("new_status_id");
            entity.Property(e => e.OldStatusId).HasColumnName("old_status_id");
            entity.Property(e => e.RequestId).HasColumnName("request_id");

            entity.HasOne(d => d.ChangedByNavigation).WithMany(p => p.RequestStatusHistories)
                .HasForeignKey(d => d.ChangedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_status_history_changed_by");

            entity.HasOne(d => d.NewStatus).WithMany(p => p.RequestStatusHistoryNewStatuses)
                .HasForeignKey(d => d.NewStatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_status_history_new_status_id");

            entity.HasOne(d => d.OldStatus).WithMany(p => p.RequestStatusHistoryOldStatuses)
                .HasForeignKey(d => d.OldStatusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_status_history_old_status_id");

            entity.HasOne(d => d.Request).WithMany(p => p.RequestStatusHistories)
                .HasForeignKey(d => d.RequestId)
                .HasConstraintName("fk_status_history_request_id");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_roles");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Name, "uq_roles_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_service_requests");

            entity.ToTable("service_requests");

            entity.HasIndex(e => e.RequestNumber, "uq_service_requests_number").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AttachmentFilename)
                .HasMaxLength(255)
                .HasColumnName("attachment_filename");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DesiredCompletionDate).HasColumnName("desired_completion_date");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.IsOtherIssue)
                .HasDefaultValue(false)
                .HasColumnName("is_other_issue");
            entity.Property(e => e.OtherIssueText).HasColumnName("other_issue_text");
            entity.Property(e => e.PriorityId).HasColumnName("priority_id");
            entity.Property(e => e.RequestNumber)
                .HasMaxLength(20)
                .HasColumnName("request_number");
            entity.Property(e => e.ServiceTypeId).HasColumnName("service_type_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Subject)
                .HasMaxLength(255)
                .HasColumnName("subject");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Device).WithMany(p => p.ServiceRequests)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_service_requests_device_id");

            entity.HasOne(d => d.Priority).WithMany(p => p.ServiceRequests)
                .HasForeignKey(d => d.PriorityId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_service_requests_priority_id");

            entity.HasOne(d => d.ServiceType).WithMany(p => p.ServiceRequests)
                .HasForeignKey(d => d.ServiceTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_service_requests_service_type_id");

            entity.HasOne(d => d.Status).WithMany(p => p.ServiceRequests)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_service_requests_status_id");

            entity.HasOne(d => d.User).WithMany(p => p.ServiceRequests)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_service_requests_user_id");
        });

        modelBuilder.Entity<ServiceType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_service_types");

            entity.ToTable("service_types");

            entity.HasIndex(e => e.Name, "uq_service_types_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_users");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "uq_users_email").IsUnique();

            entity.HasIndex(e => e.Username, "uq_users_username").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("full_name");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_users_role_id");
        });

        modelBuilder.Entity<UserDevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_user_devices");

            entity.ToTable("user_devices");

            entity.HasIndex(e => e.InventoryNumber, "uq_user_devices_inventory").IsUnique();

            entity.HasIndex(e => e.SerialNumber, "uq_user_devices_serial").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DeviceModelId).HasColumnName("device_model_id");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(100)
                .HasColumnName("device_name");
            entity.Property(e => e.InventoryNumber)
                .HasMaxLength(100)
                .HasColumnName("inventory_number");
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("last_updated");
            entity.Property(e => e.Location)
                .HasMaxLength(255)
                .HasColumnName("location");
            entity.Property(e => e.PurchaseDate).HasColumnName("purchase_date");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(100)
                .HasColumnName("serial_number");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.WarrantyUntil).HasColumnName("warranty_until");
            entity.Property(e => e.WindowsVersionId).HasColumnName("windows_version_id");

            entity.HasOne(d => d.DeviceModel).WithMany(p => p.UserDevices)
                .HasForeignKey(d => d.DeviceModelId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_user_devices_device_model_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserDevices)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_user_devices_user_id");

            entity.HasOne(d => d.WindowsVersion).WithMany(p => p.UserDevices)
                .HasForeignKey(d => d.WindowsVersionId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_user_devices_windows_version_id");
        });

        modelBuilder.Entity<VCurrentAssignment>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_current_assignment");

            entity.Property(e => e.AssignedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("assigned_at");
            entity.Property(e => e.EngineerId).HasColumnName("engineer_id");
            entity.Property(e => e.EngineerName)
                .HasMaxLength(255)
                .HasColumnName("engineer_name");
            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.RequestNumber)
                .HasMaxLength(20)
                .HasColumnName("request_number");
            entity.Property(e => e.StartedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("started_at");
        });

        modelBuilder.Entity<VDeviceFull>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_device_full");

            entity.Property(e => e.DeviceName)
                .HasMaxLength(100)
                .HasColumnName("device_name");
            entity.Property(e => e.DeviceType)
                .HasMaxLength(100)
                .HasColumnName("device_type");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.InventoryNumber)
                .HasMaxLength(100)
                .HasColumnName("inventory_number");
            entity.Property(e => e.Location)
                .HasMaxLength(255)
                .HasColumnName("location");
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(100)
                .HasColumnName("manufacturer");
            entity.Property(e => e.ModelName)
                .HasMaxLength(255)
                .HasColumnName("model_name");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(100)
                .HasColumnName("serial_number");
            entity.Property(e => e.WindowsBuild)
                .HasMaxLength(20)
                .HasColumnName("windows_build");
            entity.Property(e => e.WindowsVersion)
                .HasMaxLength(100)
                .HasColumnName("windows_version");
        });

        modelBuilder.Entity<WindowsVersion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_windows_versions");

            entity.ToTable("windows_versions");

            entity.HasIndex(e => e.VersionName, "uq_windows_versions_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BuildNumber)
                .HasMaxLength(20)
                .HasColumnName("build_number");
            entity.Property(e => e.IsSupported)
                .HasDefaultValue(true)
                .HasColumnName("is_supported");
            entity.Property(e => e.VersionName)
                .HasMaxLength(100)
                .HasColumnName("version_name");
            entity.Property(e => e.VersionNumber)
                .HasMaxLength(50)
                .HasColumnName("version_number");
        });
        modelBuilder.HasSequence("seq_request_number");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
