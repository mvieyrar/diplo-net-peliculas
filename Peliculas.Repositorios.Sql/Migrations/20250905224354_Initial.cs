using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Peliculas.Repositorios.Sql.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pelicula",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Encodedkey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Titulo = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Sinopsis = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    Trailer = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    Vista = table.Column<bool>(type: "bit", nullable: false),
                    FechaDeRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pelicula", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Archivo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ruta = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    NombreDelArchivo = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    TipoDeArchivo = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    PeliculaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Archivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Archivo_Pelicula_PeliculaId",
                        column: x => x.PeliculaId,
                        principalTable: "Pelicula",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Archivo_PeliculaId",
                table: "Archivo",
                column: "PeliculaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Archivo");

            migrationBuilder.DropTable(
                name: "Pelicula");
        }
    }
}
