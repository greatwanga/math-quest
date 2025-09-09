using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MathQuestMain.Migrations
{
    /// <inheritdoc />
    public partial class AddLoginLogTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountLoginLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    FailureReason = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LoginAttemptTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountLoginLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountLoginLogs_Accounts_UserId",
                        column: x => x.UserId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountLoginLogs_Email",
                table: "AccountLoginLogs",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_AccountLoginLogs_LoginAttemptTime",
                table: "AccountLoginLogs",
                column: "LoginAttemptTime");

            migrationBuilder.CreateIndex(
                name: "IX_AccountLoginLogs_UserId_LoginAttemptTime",
                table: "AccountLoginLogs",
                columns: new[] { "UserId", "LoginAttemptTime" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountLoginLogs");
        }
    }
}
