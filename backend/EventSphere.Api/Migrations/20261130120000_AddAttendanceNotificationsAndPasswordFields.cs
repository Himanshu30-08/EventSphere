using EventSphere.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventSphere.Api.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261130120000_AddAttendanceNotificationsAndPasswordFields")]
public partial class AddAttendanceNotificationsAndPasswordFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(name: "Attended", table: "Bookings", type: "bit", nullable: false, defaultValue: false);
        migrationBuilder.AddColumn<DateTime>(name: "AttendanceMarkedAt", table: "Bookings", type: "datetime2", nullable: true);
        migrationBuilder.AddColumn<string>(name: "PasswordResetTokenHash", table: "Users", type: "nvarchar(256)", maxLength: 256, nullable: true);
        migrationBuilder.AddColumn<DateTime>(name: "PasswordResetExpiresAt", table: "Users", type: "datetime2", nullable: true);
        migrationBuilder.CreateTable(name: "Notifications", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            UserId = table.Column<int>(type: "int", nullable: false),
            Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
            Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
            IsRead = table.Column<bool>(type: "bit", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Notifications", x => x.Id); table.ForeignKey(name: "FK_Notifications_Users_UserId", column: x => x.UserId, principalTable: "Users", principalColumn: "Id", onDelete: ReferentialAction.Cascade); });
        migrationBuilder.CreateIndex(name: "IX_Notifications_UserId", table: "Notifications", column: "UserId");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Notifications");
        migrationBuilder.DropColumn(name: "Attended", table: "Bookings");
        migrationBuilder.DropColumn(name: "AttendanceMarkedAt", table: "Bookings");
        migrationBuilder.DropColumn(name: "PasswordResetTokenHash", table: "Users");
        migrationBuilder.DropColumn(name: "PasswordResetExpiresAt", table: "Users");
    }
}
