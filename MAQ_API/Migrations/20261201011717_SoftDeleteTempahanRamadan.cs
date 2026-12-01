using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MAQ_API.Migrations
{
    /// <inheritdoc />
    public partial class SoftDeleteTempahanRamadan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "TempahanRamadans",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TempahanRamadans",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "TempahanRamadans",
                keyColumn: "TempahanRamadanId",
                keyValue: 1,
                columns: new[] { "DeletedAt", "IsDeleted" },
                values: new object[] { null, false });

            migrationBuilder.UpdateData(
                table: "TempahanRamadans",
                keyColumn: "TempahanRamadanId",
                keyValue: 2,
                columns: new[] { "DeletedAt", "IsDeleted" },
                values: new object[] { null, false });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "TempahanRamadans");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TempahanRamadans");
        }
    }
}
