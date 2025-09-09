using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MathQuestTool.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminLoginLogTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminLoginLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    FailureReason = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LoginAttemptTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminLoginLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdminLoginLogs_Admins_AdminId",
                        column: x => x.AdminId,
                        principalTable: "Admins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdminLoginLogs_AdminId_LoginAttemptTime",
                table: "AdminLoginLogs",
                columns: new[] { "AdminId", "LoginAttemptTime" });

            migrationBuilder.CreateIndex(
                name: "IX_AdminLoginLogs_Email",
                table: "AdminLoginLogs",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_AdminLoginLogs_LoginAttemptTime",
                table: "AdminLoginLogs",
                column: "LoginAttemptTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminLoginLogs");
        }
    }
}
