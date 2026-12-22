using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class BenutzerTabelle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Benutzer",
                columns: table => new
                {
                    BenutzerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Benutzername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Vorname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nachname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswortHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    GoogleID = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Rolle = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Beitrittsdatum = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "cast(getdate() as date)"),
                    Sprache = table.Column<string>(type: "char(2)", nullable: false, defaultValue: "de"),
                    ZuegeOeffentlich = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    LokAdresseVon = table.Column<int>(type: "int", nullable: true),
                    LokAdresseBis = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Benutzer", x => x.BenutzerID);
                    table.CheckConstraint("CK_Benutzer_Login", "[PasswortHash] is not null or [GoogleID] is not null");
                    table.CheckConstraint("CK_Benutzer_LokAdressen", "([LokAdresseVon] is null and [LokAdresseBis] is null) or ([LokAdresseVon] between 1 and 9999 and [LokAdresseBis] between 1 and 9999 and [LokAdresseVon] <= [LokAdresseBis])");
                    table.CheckConstraint("CK_Benutzer_Rolle", "[Rolle] in ('Mitglied', 'Admin')");
                    table.CheckConstraint("CK_Benutzer_Sprache", "[Sprache] in ('de', 'en', 'hu')");
                });

            migrationBuilder.InsertData(
                table: "Benutzer",
                columns: new[] { "BenutzerID", "Beitrittsdatum", "Benutzername", "Email", "GoogleID", "LokAdresseBis", "LokAdresseVon", "Nachname", "PasswortHash", "Rolle", "Sprache", "Vorname" },
                values: new object[,]
                {
                    { 1, new DateOnly(2004, 1, 1), "admin", "admin@svve.local", null, 99, 1, "SVVE", "AQAAAAIAAYagAAAAEDBZcXoPpR1i6GxZBSNd4Yreubr/0qmSt+0Fmf8pZyJPjcMinMPoX/onHliAbqu5Dw==", "Admin", "hu", "Admin" },
                    { 2, new DateOnly(2025, 9, 1), "mitglied", "mitglied@svve.local", null, 199, 100, "Mitglied", "AQAAAAIAAYagAAAAEIkqfk5/1vBAx5I84N4kJ9y6k1jESFCBqtBDAu5XVzHCsEF3XFE/7GdhOBlcBsJUWw==", "Mitglied", "de", "Test" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Benutzer_Benutzername",
                table: "Benutzer",
                column: "Benutzername",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Benutzer_Email",
                table: "Benutzer",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Benutzer_GoogleID",
                table: "Benutzer",
                column: "GoogleID",
                unique: true,
                filter: "[GoogleID] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Benutzer");
        }
    }
}
