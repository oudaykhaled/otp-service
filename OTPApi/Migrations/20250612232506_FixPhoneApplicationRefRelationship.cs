using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OTPApi.Migrations
{
    /// <inheritdoc />
    public partial class FixPhoneApplicationRefRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Phones_ApplicationRef_ApplicationRefApplicationId",
                table: "Phones");

            migrationBuilder.DropIndex(
                name: "IX_Phones_ApplicationRefApplicationId",
                table: "Phones");

            migrationBuilder.DropColumn(
                name: "ApplicationRefApplicationId",
                table: "Phones");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_ApplicationId",
                table: "Phones",
                column: "ApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Phones_ApplicationRef_ApplicationId",
                table: "Phones",
                column: "ApplicationId",
                principalTable: "ApplicationRef",
                principalColumn: "ApplicationId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Phones_ApplicationRef_ApplicationId",
                table: "Phones");

            migrationBuilder.DropIndex(
                name: "IX_Phones_ApplicationId",
                table: "Phones");

            migrationBuilder.AddColumn<Guid>(
                name: "ApplicationRefApplicationId",
                table: "Phones",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Phones_ApplicationRefApplicationId",
                table: "Phones",
                column: "ApplicationRefApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Phones_ApplicationRef_ApplicationRefApplicationId",
                table: "Phones",
                column: "ApplicationRefApplicationId",
                principalTable: "ApplicationRef",
                principalColumn: "ApplicationId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
