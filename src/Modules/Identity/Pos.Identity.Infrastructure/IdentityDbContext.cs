using Microsoft.EntityFrameworkCore;
namespace Pos.Identity.Infrastructure;
public abstract class SoftDeletable { public bool IsDeleted { get; set; } }
public sealed class User : SoftDeletable { public Guid Id { get; set; } = Guid.CreateVersion7(); public required string UserName { get; set; } public required string PasswordHash { get; set; } public bool IsActive { get; set; } = true; public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow; public ICollection<UserRole> UserRoles { get; set; } = []; }
public sealed class Role : SoftDeletable { public Guid Id { get; set; } = Guid.CreateVersion7(); public required string Name { get; set; } public ICollection<UserRole> UserRoles { get; set; } = []; public ICollection<RolePermission> Permissions { get; set; } = []; }
public sealed class UserRole { public Guid UserId { get; set; } public User User { get; set; } = null!; public Guid RoleId { get; set; } public Role Role { get; set; } = null!; }
public sealed class RolePermission { public Guid RoleId { get; set; } public Role Role { get; set; } = null!; public required string Permission { get; set; } }
public sealed class RefreshToken { public Guid Id { get; set; } = Guid.CreateVersion7(); public Guid UserId { get; set; } public required string TokenHash { get; set; } public DateTimeOffset ExpiresAt { get; set; } public DateTimeOffset? RevokedAt { get; set; } }
public sealed class AuditEntry { public Guid Id { get; set; } = Guid.CreateVersion7(); public Guid? UserId { get; set; } public required string Action { get; set; } public required string EntityName { get; set; } public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow; public string? IpAddress { get; set; } }
public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
 public DbSet<User> Users => Set<User>(); public DbSet<Role> Roles => Set<Role>(); public DbSet<UserRole> UserRoles => Set<UserRole>(); public DbSet<RolePermission> RolePermissions => Set<RolePermission>(); public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>(); public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
 protected override void OnModelCreating(ModelBuilder model)
 { model.HasDefaultSchema("identity"); model.Entity<User>().HasQueryFilter(x=>!x.IsDeleted).HasIndex(x=>x.UserName).IsUnique(); model.Entity<Role>().HasQueryFilter(x=>!x.IsDeleted).HasIndex(x=>x.Name).IsUnique(); model.Entity<UserRole>().HasKey(x=>new{x.UserId,x.RoleId}); model.Entity<RolePermission>().HasKey(x=>new{x.RoleId,x.Permission}); model.Entity<RefreshToken>().HasIndex(x=>x.TokenHash).IsUnique(); model.Entity<RefreshToken>().HasIndex(x=>new{x.UserId,x.ExpiresAt}); model.Entity<User>().HasMany(x=>x.UserRoles).WithOne(x=>x.User).HasForeignKey(x=>x.UserId); model.Entity<Role>().HasMany(x=>x.UserRoles).WithOne(x=>x.Role).HasForeignKey(x=>x.RoleId); model.Entity<Role>().HasMany(x=>x.Permissions).WithOne(x=>x.Role).HasForeignKey(x=>x.RoleId); }
}
