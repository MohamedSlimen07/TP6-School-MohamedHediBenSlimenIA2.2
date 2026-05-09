using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Schools",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Director", "Name", "Sections", "WebSite" },
                values: new object[] { "Mohamed Ben Ahmed", "Eniso", "IA, GTE, GMP", "https://eniso.rnu.tn/" });

            migrationBuilder.UpdateData(
                table: "Schools",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Director", "Name", "Sections", "WebSite" },
                values: new object[] { "Mohamed Mansour", "ISSATMH", "TIC, EEA", "https://issatmh.rnu.tn/" });

            migrationBuilder.UpdateData(
                table: "Schools",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Sections" },
                values: new object[] { "ISET Ksar Hellal", "MEC, Textille" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Schools",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Director", "Name", "Sections", "WebSite" },
                values: new object[] { "Ahmed Ben Ali", "Lycée Pilote de Sousse", "Sciences, Maths, Lettres", "https://lycee-pilote-sousse.tn" });

            migrationBuilder.UpdateData(
                table: "Schools",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Director", "Name", "Sections", "WebSite" },
                values: new object[] { "Fatima Mansouri", "Collège Ibn Khaldoun", "Sciences, Technologie", "https://college-ibn-khaldoun.tn" });

            migrationBuilder.UpdateData(
                table: "Schools",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Sections" },
                values: new object[] { "École Primaire El Amal", "Primaire" });
        }
    }
}
