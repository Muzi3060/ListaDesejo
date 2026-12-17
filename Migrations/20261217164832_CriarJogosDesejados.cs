using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ListaDesejo.Migrations;

/// <inheritdoc />
public partial class _20261217164832_CriarJogosDesejados : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "JogosDesejados",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Titulo = table.Column<string>(type: "TEXT", nullable: false),
                Preco = table.Column<decimal>(type: "TEXT", nullable: false),
                AdicionadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JogosDesejados", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "JogosDesejados");
    }
}
