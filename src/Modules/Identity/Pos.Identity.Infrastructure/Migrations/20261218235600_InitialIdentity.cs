using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace Pos.Identity.Infrastructure.Migrations;
public partial class InitialIdentity : Migration
{
 protected override void Up(MigrationBuilder m)
 {
  m.EnsureSchema(name:"identity");
  m.CreateTable(name:"Roles",schema:"identity",columns:t=>new { Id=t.Column<Guid>(type:"uniqueidentifier",nullable:false), Name=t.Column<string>(type:"nvarchar(200)",maxLength:200,nullable:false), IsDeleted=t.Column<bool>(type:"bit",nullable:false) },constraints:t=>t.PrimaryKey("PK_Roles",x=>x.Id));
  m.CreateTable(name:"Users",schema:"identity",columns:t=>new { Id=t.Column<Guid>(type:"uniqueidentifier",nullable:false), UserName=t.Column<string>(type:"nvarchar(200)",maxLength:200,nullable:false), PasswordHash=t.Column<string>(type:"nvarchar(500)",maxLength:500,nullable:false), IsActive=t.Column<bool>(type:"bit",nullable:false), CreatedAt=t.Column<DateTimeOffset>(type:"datetimeoffset",nullable:false), IsDeleted=t.Column<bool>(type:"bit",nullable:false) },constraints:t=>t.PrimaryKey("PK_Users",x=>x.Id));
  m.CreateTable(name:"AuditEntries",schema:"identity",columns:t=>new { Id=t.Column<Guid>(type:"uniqueidentifier",nullable:false), UserId=t.Column<Guid>(type:"uniqueidentifier",nullable:true), Action=t.Column<string>(type:"nvarchar(100)",maxLength:100,nullable:false), EntityName=t.Column<string>(type:"nvarchar(200)",maxLength:200,nullable:false), CreatedAt=t.Column<DateTimeOffset>(type:"datetimeoffset",nullable:false), IpAddress=t.Column<string>(type:"nvarchar(64)",maxLength:64,nullable:true) },constraints:t=>t.PrimaryKey("PK_AuditEntries",x=>x.Id));
  m.CreateTable(name:"RefreshTokens",schema:"identity",columns:t=>new { Id=t.Column<Guid>(type:"uniqueidentifier",nullable:false), UserId=t.Column<Guid>(type:"uniqueidentifier",nullable:false), TokenHash=t.Column<string>(type:"nvarchar(128)",maxLength:128,nullable:false), ExpiresAt=t.Column<DateTimeOffset>(type:"datetimeoffset",nullable:false), RevokedAt=t.Column<DateTimeOffset>(type:"datetimeoffset",nullable:true) },constraints:t=>{t.PrimaryKey("PK_RefreshTokens",x=>x.Id);t.ForeignKey("FK_RefreshTokens_Users_UserId",x=>x.UserId,"Users","Id",principalSchema:"identity",onDelete:ReferentialAction.Cascade);});
  m.CreateTable(name:"UserRoles",schema:"identity",columns:t=>new { UserId=t.Column<Guid>(type:"uniqueidentifier",nullable:false), RoleId=t.Column<Guid>(type:"uniqueidentifier",nullable:false) },constraints:t=>{t.PrimaryKey("PK_UserRoles",x=>new{x.UserId,x.RoleId});t.ForeignKey("FK_UserRoles_Users_UserId",x=>x.UserId,"Users","Id",principalSchema:"identity",onDelete:ReferentialAction.Cascade);t.ForeignKey("FK_UserRoles_Roles_RoleId",x=>x.RoleId,"Roles","Id",principalSchema:"identity",onDelete:ReferentialAction.Cascade);});
  m.CreateTable(name:"RolePermissions",schema:"identity",columns:t=>new { RoleId=t.Column<Guid>(type:"uniqueidentifier",nullable:false), Permission=t.Column<string>(type:"nvarchar(200)",maxLength:200,nullable:false) },constraints:t=>{t.PrimaryKey("PK_RolePermissions",x=>new{x.RoleId,x.Permission});t.ForeignKey("FK_RolePermissions_Roles_RoleId",x=>x.RoleId,"Roles","Id",principalSchema:"identity",onDelete:ReferentialAction.Cascade);});
  m.CreateIndex(name:"IX_Roles_Name",schema:"identity",table:"Roles",column:"Name",unique:true);
  m.CreateIndex(name:"IX_Users_UserName",schema:"identity",table:"Users",column:"UserName",unique:true);
  m.CreateIndex(name:"IX_RefreshTokens_TokenHash",schema:"identity",table:"RefreshTokens",column:"TokenHash",unique:true);
  m.CreateIndex(name:"IX_RefreshTokens_UserId_ExpiresAt",schema:"identity",table:"RefreshTokens",columns:new[]{"UserId","ExpiresAt"});
 }
 protected override void Down(MigrationBuilder m) { m.DropTable(name:"AuditEntries",schema:"identity");m.DropTable(name:"RolePermissions",schema:"identity");m.DropTable(name:"UserRoles",schema:"identity");m.DropTable(name:"RefreshTokens",schema:"identity");m.DropTable(name:"Roles",schema:"identity");m.DropTable(name:"Users",schema:"identity"); }
}
