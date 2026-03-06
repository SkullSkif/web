using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace lab1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Valeras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Health = table.Column<int>(type: "INTEGER", maxLength: 100, nullable: false, defaultValue: 100),
                    Mana = table.Column<int>(type: "INTEGER", maxLength: 100, nullable: false, defaultValue: 0),
                    Joy = table.Column<int>(type: "INTEGER", maxLength: 20, nullable: false, defaultValue: 0),
                    Fatigue = table.Column<int>(type: "INTEGER", maxLength: 100, nullable: false, defaultValue: 0),
                    Cash = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Valeras", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Valeras");
        }
    }
}
