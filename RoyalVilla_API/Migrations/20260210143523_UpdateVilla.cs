using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoyalVilla_API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVilla : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Villa",
                newName: "Details");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "Villa",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.Sql(
        @"ALTER TABLE ""Villa"" ALTER COLUMN ""Rate"" TYPE double precision 
          USING CASE 
                    WHEN ""Rate"" ~ '^[0-9]+(\.[0-9]+)?$' THEN ""Rate""::double precision 
                    ELSE 0 
                END");

            migrationBuilder.AlterColumn<string>(
                name: "ImgUrl",
                table: "Villa",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Details",
                table: "Villa",
                newName: "Description");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "Villa",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Rate",
                table: "Villa",
                type: "text",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AlterColumn<string>(
                name: "ImgUrl",
                table: "Villa",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}
