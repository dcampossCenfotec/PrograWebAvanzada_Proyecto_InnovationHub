using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnovationHub.ServidorNet.Migrations
{
    /// <inheritdoc />
    public partial class InitiativeSearchIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PublicSearchText",
                table: "Initiatives",
                type: "nvarchar(1100)",
                maxLength: 1100,
                nullable: true,
                collation: "Latin1_General_100_BIN2");

            migrationBuilder.AddColumn<string>(
                name: "SearchText",
                table: "Initiatives",
                type: "nvarchar(2400)",
                maxLength: 2400,
                nullable: true,
                collation: "Latin1_General_100_BIN2");

            migrationBuilder.AddColumn<string>(
                name: "TitleNormalized",
                table: "Initiatives",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                collation: "Latin1_General_100_BIN2");

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000001"),
                columns: new[] { "PublicSearchText", "SearchText", "TitleNormalized" },
                values: new object[] { "huertos escolares crear huertos educativos en escuelas publicas.", "huertos escolares crear huertos educativos en escuelas publicas. sostenibilidad escuelas", "huertos escolares" });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000002"),
                columns: new[] { "PublicSearchText", "SearchText", "TitleNormalized" },
                values: new object[] { "accesibilidad urbana identificar rutas accesibles para personas con movilidad reducida.", "accesibilidad urbana identificar rutas accesibles para personas con movilidad reducida. accesibilidad mapa", "accesibilidad urbana" });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000003"),
                columns: new[] { "PublicSearchText", "SearchText", "TitleNormalized" },
                values: new object[] { "reto de reciclaje inteligente proponer un sistema para facilitar la separacion de residuos.", "reto de reciclaje inteligente proponer un sistema para facilitar la separacion de residuos. reciclaje", "reto de reciclaje inteligente" });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000004"),
                columns: new[] { "PublicSearchText", "SearchText", "TitleNormalized" },
                values: new object[] { "mentorias tecnologicas vincular estudiantes con mentores voluntarios de la institucion.", "mentorias tecnologicas vincular estudiantes con mentores voluntarios de la institucion. mentoria", "mentorias tecnologicas" });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000005"),
                columns: new[] { "PublicSearchText", "SearchText", "TitleNormalized" },
                values: new object[] { "banco de alimentos coordinar donaciones con organizaciones locales y familias.", "banco de alimentos coordinar donaciones con organizaciones locales y familias. alimentos donaciones", "banco de alimentos" });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000006"),
                columns: new[] { "PublicSearchText", "SearchText", "TitleNormalized" },
                values: new object[] { "datos de calidad del aire visualizar lecturas ambientales en un tablero comprensible.", "datos de calidad del aire visualizar lecturas ambientales en un tablero comprensible. datos ambiente", "datos de calidad del aire" });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000007"),
                columns: new[] { "PublicSearchText", "SearchText", "TitleNormalized" },
                values: new object[] { "lectura compartida organizar intercambio de libros entre vecinos y estudiantes.", "lectura compartida organizar intercambio de libros entre vecinos y estudiantes. lectura", "lectura compartida" });

            migrationBuilder.UpdateData(
                table: "Initiatives",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-4000-8000-000000000008"),
                columns: new[] { "PublicSearchText", "SearchText", "TitleNormalized" },
                values: new object[] { "orientacion laboral crear recursos y practicas guiadas para entrevistas laborales.", "orientacion laboral crear recursos y practicas guiadas para entrevistas laborales. empleo entrevistas", "orientacion laboral" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PublicSearchText",
                table: "Initiatives");

            migrationBuilder.DropColumn(
                name: "SearchText",
                table: "Initiatives");

            migrationBuilder.DropColumn(
                name: "TitleNormalized",
                table: "Initiatives");
        }
    }
}
