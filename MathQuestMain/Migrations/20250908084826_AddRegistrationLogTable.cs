using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MathQuestMain.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrationLogTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EmailConfirmedDate",
                table: "Accounts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstLoginDate",
                table: "Accounts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationIp",
                table: "Accounts",
                type: "nvarchar(45)",
                maxLength: 45,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationReferrer",
                table: "Accounts",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationSource",
                table: "Accounts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationUserAgent",
                table: "Accounts",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalLoginCount",
                table: "Accounts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AccountRegistrationLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    FailureReason = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReferrerUrl = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RegistrationSource = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AttemptTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountRegistrationLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountRegistrationLogs_Accounts_UserId",
                        column: x => x.UserId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountRegistrationLogs_AttemptTime",
                table: "AccountRegistrationLogs",
                column: "AttemptTime");

            migrationBuilder.CreateIndex(
                name: "IX_AccountRegistrationLogs_Email",
                table: "AccountRegistrationLogs",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_AccountRegistrationLogs_IsSuccess",
                table: "AccountRegistrationLogs",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_AccountRegistrationLogs_IsSuccess_AttemptTime",
                table: "AccountRegistrationLogs",
                columns: new[] { "IsSuccess", "AttemptTime" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountRegistrationLogs_UserId",
                table: "AccountRegistrationLogs",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountRegistrationLogs");

            migrationBuilder.DropColumn(
                name: "EmailConfirmedDate",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "FirstLoginDate",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "RegistrationIp",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "RegistrationReferrer",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "RegistrationSource",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "RegistrationUserAgent",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "TotalLoginCount",
                table: "Accounts");
        }
    }
}
