using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace magaza.Data.Migrations
{
    /// <inheritdoc />
    public partial class IletisimGuncelleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Iletisimler",
                table: "Iletisimler");

            migrationBuilder.RenameTable(
                name: "Iletisimler",
                newName: "Iletisims");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Iletisims",
                table: "Iletisims",
                column: "IletisimId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Iletisims",
                table: "Iletisims");

            migrationBuilder.RenameTable(
                name: "Iletisims",
                newName: "Iletisimler");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Iletisimler",
                table: "Iletisimler",
                column: "IletisimId");
        }
    }
}
