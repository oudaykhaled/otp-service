using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OTPApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApplicationRef",
                columns: table => new
                {
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationName = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationRef", x => x.ApplicationId);
                });

            migrationBuilder.CreateTable(
                name: "Phones",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PhoneNumber = table.Column<string>(type: "text", nullable: false),
                    OTPSentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OTP = table.Column<string>(type: "text", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationRefApplicationId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Phones", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Phones_ApplicationRef_ApplicationRefApplicationId",
                        column: x => x.ApplicationRefApplicationId,
                        principalTable: "ApplicationRef",
                        principalColumn: "ApplicationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ApplicationRef",
                columns: new[] { "ApplicationId", "ApplicationName" },
                values: new object[,]
                {
                    { new Guid("0d51afe1-499f-4a29-a55a-36d2dd223b01"), "SalonHub" },
                    { new Guid("0d51afe1-499f-4a29-a55a-36d2dd223b02"), "NeoCare" },
                    { new Guid("0d51afe1-499f-4a29-a55a-36d2dd223b03"), "Icare" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Phones_ApplicationRefApplicationId",
                table: "Phones",
                column: "ApplicationRefApplicationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Phones");

            migrationBuilder.DropTable(
                name: "ApplicationRef");
        }
    }
}
