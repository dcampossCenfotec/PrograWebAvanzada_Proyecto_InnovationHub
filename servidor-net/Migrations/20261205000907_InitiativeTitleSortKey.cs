using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnovationHub.ServidorNet.Migrations
{
    /// <inheritdoc />
    public partial class InitiativeTitleSortKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "TitleSortKey",
                table: "Initiatives",
                type: "varbinary(1200)",
                maxLength: 1200,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000001"),
                column: "TitleSortKey",
                value: new byte[] { 104, 117, 101, 114, 116, 111, 115, 32, 101, 115, 99, 111, 108, 97, 114, 101, 115 });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000002"),
                column: "TitleSortKey",
                value: new byte[] { 97, 99, 99, 101, 115, 105, 98, 105, 108, 105, 100, 97, 100, 32, 117, 114, 98, 97, 110, 97 });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000003"),
                column: "TitleSortKey",
                value: new byte[] { 114, 101, 116, 111, 32, 100, 101, 32, 114, 101, 99, 105, 99, 108, 97, 106, 101, 32, 105, 110, 116, 101, 108, 105, 103, 101, 110, 116, 101 });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000004"),
                column: "TitleSortKey",
                value: new byte[] { 109, 101, 110, 116, 111, 114, 105, 97, 115, 32, 116, 101, 99, 110, 111, 108, 111, 103, 105, 99, 97, 115 });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000005"),
                column: "TitleSortKey",
                value: new byte[] { 98, 97, 110, 99, 111, 32, 100, 101, 32, 97, 108, 105, 109, 101, 110, 116, 111, 115 });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000006"),
                column: "TitleSortKey",
                value: new byte[] { 100, 97, 116, 111, 115, 32, 100, 101, 32, 99, 97, 108, 105, 100, 97, 100, 32, 100, 101, 108, 32, 97, 105, 114, 101 });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000007"),
                column: "TitleSortKey",
                value: new byte[] { 108, 101, 99, 116, 117, 114, 97, 32, 99, 111, 109, 112, 97, 114, 116, 105, 100, 97 });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000008"),
                column: "TitleSortKey",
                value: new byte[] { 111, 114, 105, 101, 110, 116, 97, 99, 105, 111, 110, 32, 108, 97, 98, 111, 114, 97, 108 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TitleSortKey",
                table: "Initiatives");
        }
    }
}
