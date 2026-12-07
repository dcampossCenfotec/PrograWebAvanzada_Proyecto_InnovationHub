using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnovationHub.ServidorNet.Migrations
{
    /// <inheritdoc />
    public partial class ExpandInitiativeTagKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_InitiativeTags_NormalizedValue",
                table: "InitiativeTags");

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedValue",
                table: "InitiativeTags",
                type: "nvarchar(161)",
                maxLength: 161,
                nullable: false,
                collation: "Latin1_General_100_BIN2",
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40,
                oldCollation: "Latin1_General_100_BIN2");

            migrationBuilder.AddCheckConstraint(
                name: "CK_InitiativeTags_NormalizedValue",
                table: "InitiativeTags",
                sql: "DATALENGTH(LTRIM(RTRIM([NormalizedValue])))/2 BETWEEN 1 AND 161");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_InitiativeTags_NormalizedValue",
                table: "InitiativeTags");

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedValue",
                table: "InitiativeTags",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                collation: "Latin1_General_100_BIN2",
                oldClrType: typeof(string),
                oldType: "nvarchar(161)",
                oldMaxLength: 161,
                oldCollation: "Latin1_General_100_BIN2");

            migrationBuilder.AddCheckConstraint(
                name: "CK_InitiativeTags_NormalizedValue",
                table: "InitiativeTags",
                sql: "DATALENGTH(LTRIM(RTRIM([NormalizedValue])))/2 BETWEEN 1 AND 40");
        }
    }
}
