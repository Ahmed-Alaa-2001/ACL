using Microsoft.EntityFrameworkCore;
using ACL.Models;

namespace ACL.Data
{
    public class ACLDbContext : DbContext
    {
        public ACLDbContext(DbContextOptions<ACLDbContext> options) : base(options) { }

        public DbSet<Permission> Permissions { get; set; }
        public DbSet<PermissionGroup> PermissionGroups { get; set; }
        public DbSet<UserGroup> UserGroups { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserPermissionIndex> UserPermissionIndexes { get; set; }

        public DbSet<PermissionGroupPermission> PermissionGroupPermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<UserPermissionGroup> UserPermissionGroups { get; set; }
        public DbSet<UserUserGroup> UserUserGroups { get; set; }
        public DbSet<UserGroupPermission> UserGroupPermissions { get; set; }
        public DbSet<UserGroupPermissionGroup> UserGroupPermissionGroups { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PermissionGroupPermission>()
                .HasKey(pgp => new { pgp.PermissionGroupId, pgp.PermissionId });

            modelBuilder.Entity<UserPermission>()
                .HasKey(up => new { up.UserId, up.PermissionId });

            modelBuilder.Entity<UserPermissionGroup>()
                .HasKey(upg => new { upg.UserId, upg.PermissionGroupId });

            modelBuilder.Entity<UserUserGroup>()
                .HasKey(uug => new { uug.UserId, uug.UserGroupId });

            modelBuilder.Entity<UserGroupPermission>()
                .HasKey(ugp => new { ugp.UserGroupId, ugp.PermissionId });

            modelBuilder.Entity<UserGroupPermissionGroup>()
                .HasKey(ugpg => new { ugpg.UserGroupId, ugpg.PermissionGroupId });

            modelBuilder.Entity<PermissionGroupPermission>()
                .HasOne(pgp => pgp.PermissionGroup)
                .WithMany(pg => pg.PermissionGroupPermissions)
                .HasForeignKey(pgp => pgp.PermissionGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PermissionGroupPermission>()
                .HasOne(pgp => pgp.Permission)
                .WithMany(p => p.PermissionGroupPermissions)
                .HasForeignKey(pgp => pgp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserPermission>()
                .HasOne(up => up.User)
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserPermission>()
                .HasOne(up => up.Permission)
                .WithMany(p => p.UserPermissions)
                .HasForeignKey(up => up.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserPermissionGroup>()
                .HasOne(upg => upg.User)
                .WithMany(u => u.UserPermissionGroups)
                .HasForeignKey(upg => upg.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserPermissionGroup>()
                .HasOne(upg => upg.PermissionGroup)
                .WithMany(pg => pg.UserPermissionGroups)
                .HasForeignKey(upg => upg.PermissionGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserUserGroup>()
                .HasOne(uug => uug.User)
                .WithMany(u => u.UserUserGroups)
                .HasForeignKey(uug => uug.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserUserGroup>()
                .HasOne(uug => uug.UserGroup)
                .WithMany(ug => ug.UserUserGroups)
                .HasForeignKey(uug => uug.UserGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserGroupPermission>()
                .HasOne(ugp => ugp.UserGroup)
                .WithMany(ug => ug.UserGroupPermissions)
                .HasForeignKey(ugp => ugp.UserGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserGroupPermission>()
                .HasOne(ugp => ugp.Permission)
                .WithMany(p => p.UserGroupPermissions)
                .HasForeignKey(ugp => ugp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserGroupPermissionGroup>()
                .HasOne(ugpg => ugpg.UserGroup)
                .WithMany(ug => ug.UserGroupPermissionGroups)
                .HasForeignKey(ugpg => ugpg.UserGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserGroupPermissionGroup>()
                .HasOne(ugpg => ugpg.PermissionGroup)
                .WithMany(pg => pg.UserGroupPermissionGroups)
                .HasForeignKey(ugpg => ugpg.PermissionGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserPermissionIndex>()
                .HasOne(upi => upi.User)
                .WithMany(u => u.UserPermissionIndexes)
                .HasForeignKey(upi => upi.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Permission>()
                .HasIndex(p => p.Name)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<UserPermissionIndex>()
                .HasIndex(upi => new { upi.UserId, upi.PermissionName })
                .IsUnique();

            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.CreatedByUser)
                .WithMany()
                .HasForeignKey(i => i.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Invoice>()
                .HasIndex(i => i.InvoiceNumber)
                .IsUnique();

            modelBuilder.Entity<Invoice>()
                .Property(i => i.Amount)
                .HasPrecision(18, 2);

            SeedData(modelBuilder);
        }

       private void SeedData(ModelBuilder modelBuilder)
{
    // A fixed, hardcoded DateTime value to use for seeding data.
    var fixedDate = DateTime.Parse("2024-01-01T10:00:00Z");

    modelBuilder.Entity<Permission>().HasData(
        new Permission { Id = 1, Name = "user.read", Description = "Read user information", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new Permission { Id = 2, Name = "user.write", Description = "Create/Update user information", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new Permission { Id = 3, Name = "user.delete", Description = "Delete users", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new Permission { Id = 4, Name = "invoice.read", Description = "Read invoices", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new Permission { Id = 5, Name = "invoice.write", Description = "Create/Update invoices", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new Permission { Id = 6, Name = "invoice.delete", Description = "Delete invoices", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new Permission { Id = 7, Name = "report.read", Description = "Read reports", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new Permission { Id = 8, Name = "admin.access", Description = "Admin panel access", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new Permission { Id = 9, Name = "invoice.read.all", Description = "Read all invoices in system", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new Permission { Id = 10, Name = "invoice.admin", Description = "Full invoice administration", CreatedAt = fixedDate, UpdatedAt = fixedDate }
    );

    modelBuilder.Entity<PermissionGroup>().HasData(
        new PermissionGroup { Id = 1, Name = "User Management", Description = "User CRUD operations", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new PermissionGroup { Id = 2, Name = "Invoice Management", Description = "Invoice CRUD operations", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new PermissionGroup { Id = 3, Name = "Admin Full Access", Description = "Full system access", CreatedAt = fixedDate, UpdatedAt = fixedDate }
    );

    modelBuilder.Entity<UserGroup>().HasData(
        new UserGroup { Id = 1, Name = "Administrators", Description = "System administrators", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new UserGroup { Id = 2, Name = "Managers", Description = "Department managers", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new UserGroup { Id = 3, Name = "Employees", Description = "Regular employees", CreatedAt = fixedDate, UpdatedAt = fixedDate }
    );

    modelBuilder.Entity<User>().HasData(
        new User { Id = 1, Username = "admin", Email = "admin@company.com", FirstName = "System", LastName = "Administrator", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new User { Id = 2, Username = "manager", Email = "manager@company.com", FirstName = "John", LastName = "Manager", CreatedAt = fixedDate, UpdatedAt = fixedDate },
        new User { Id = 3, Username = "employee", Email = "employee@company.com", FirstName = "Jane", LastName = "Employee", CreatedAt = fixedDate, UpdatedAt = fixedDate }
    );

    modelBuilder.Entity<PermissionGroupPermission>().HasData(
        new PermissionGroupPermission { PermissionGroupId = 1, PermissionId = 1, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 1, PermissionId = 2, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 1, PermissionId = 3, AssignedAt = fixedDate },

        new PermissionGroupPermission { PermissionGroupId = 2, PermissionId = 4, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 2, PermissionId = 5, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 2, PermissionId = 6, AssignedAt = fixedDate },

        new PermissionGroupPermission { PermissionGroupId = 3, PermissionId = 1, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 3, PermissionId = 2, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 3, PermissionId = 3, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 3, PermissionId = 4, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 3, PermissionId = 5, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 3, PermissionId = 6, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 3, PermissionId = 7, AssignedAt = fixedDate },
        new PermissionGroupPermission { PermissionGroupId = 3, PermissionId = 8, AssignedAt = fixedDate }
    );

    modelBuilder.Entity<UserUserGroup>().HasData(
        new UserUserGroup { UserId = 1, UserGroupId = 1, AssignedAt = fixedDate },
        new UserUserGroup { UserId = 2, UserGroupId = 2, AssignedAt = fixedDate },
        new UserUserGroup { UserId = 3, UserGroupId = 3, AssignedAt = fixedDate }
    );

    modelBuilder.Entity<UserGroupPermissionGroup>().HasData(
        new UserGroupPermissionGroup { UserGroupId = 1, PermissionGroupId = 3, AssignedAt = fixedDate },
        new UserGroupPermissionGroup { UserGroupId = 2, PermissionGroupId = 1, AssignedAt = fixedDate },
        new UserGroupPermissionGroup { UserGroupId = 2, PermissionGroupId = 2, AssignedAt = fixedDate }
    );

    modelBuilder.Entity<Invoice>().HasData(
        new Invoice
        {
            Id = 1,
            InvoiceNumber = "INV-2024-0001",
            CustomerId = 1001,
            CustomerName = "Acme Corp",
            Description = "Software development services - January 2024",
            Amount = 5000.00m,
            InvoiceDate = DateTime.Parse("2024-01-21"),
            DueDate = DateTime.Parse("2024-02-20"),
            Status = InvoiceStatus.Sent,
            CreatedByUserId = 1,
            CreatedAt = fixedDate,
            UpdatedAt = fixedDate
        },
        new Invoice
        {
            Id = 2,
            InvoiceNumber = "INV-2024-0002",
            CustomerId = 1002,
            CustomerName = "Tech Solutions LLC",
            Description = "Consulting services - February 2024",
            Amount = 3500.00m,
            InvoiceDate = DateTime.Parse("2024-02-25"),
            DueDate = DateTime.Parse("2024-03-25"),
            Status = InvoiceStatus.Draft,
            CreatedByUserId = 2,
            CreatedAt = fixedDate,
            UpdatedAt = fixedDate
        },
        new Invoice
        {
            Id = 3,
            InvoiceNumber = "INV-2024-0003",
            CustomerId = 1003,
            CustomerName = "StartupXYZ",
            Description = "Monthly retainer - March 2024",
            Amount = 7500.00m,
            InvoiceDate = DateTime.Parse("2024-03-15"),
            DueDate = DateTime.Parse("2024-04-15"),
            Status = InvoiceStatus.Paid,
            CreatedByUserId = 1,
            CreatedAt = fixedDate,
            UpdatedAt = fixedDate
        }
    );
}

    }
}