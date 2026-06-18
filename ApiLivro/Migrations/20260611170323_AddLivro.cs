using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiLivro.Migrations;

/// <inheritdoc />
public partial class AddLivro : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Livros",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Autor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AnoPublicacao = table.Column<int>(type: "int", nullable: false),
                QuantidadePagina = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Livros", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Livros");
    }
}
