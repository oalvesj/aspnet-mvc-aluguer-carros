using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Osni_CRUD.Migrations
{
    /// <inheritdoc />
    public partial class CriarBaseDados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alugueres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Cliente = table.Column<string>(type: "TEXT", nullable: false),
                    Vendedor = table.Column<string>(type: "TEXT", nullable: false),
                    Veiculo = table.Column<string>(type: "TEXT", nullable: false),
                    DataAluguer = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alugueres", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alugueres");
        }
    }
}
