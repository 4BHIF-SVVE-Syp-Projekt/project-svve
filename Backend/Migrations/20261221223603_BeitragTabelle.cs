using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class BeitragTabelle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Beitrag",
                columns: table => new
                {
                    BeitragID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BenutzerID = table.Column<int>(type: "int", nullable: false),
                    Jahr = table.Column<short>(type: "smallint", nullable: false),
                    Monat = table.Column<byte>(type: "tinyint", nullable: false),
                    BezahltAm = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beitrag", x => x.BeitragID);
                    table.CheckConstraint("CK_Beitrag_Monat", "[Monat] between 1 and 12");
                    table.ForeignKey(
                        name: "FK_Beitrag_Benutzer_BenutzerID",
                        column: x => x.BenutzerID,
                        principalTable: "Benutzer",
                        principalColumn: "BenutzerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Beitrag",
                columns: new[] { "BeitragID", "BenutzerID", "BezahltAm", "Jahr", "Monat" },
                values: new object[,]
                {
                    { 1, 2, new DateOnly(2025, 9, 3), (short)2025, (byte)9 },
                    { 2, 2, new DateOnly(2025, 10, 2), (short)2025, (byte)10 },
                    { 3, 2, new DateOnly(2025, 11, 5), (short)2025, (byte)11 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Beitrag_BenutzerID_Jahr_Monat",
                table: "Beitrag",
                columns: new[] { "BenutzerID", "Jahr", "Monat" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Beitrag");
        }
    }
}
