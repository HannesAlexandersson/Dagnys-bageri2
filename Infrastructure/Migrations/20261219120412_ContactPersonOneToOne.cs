using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ContactPersonOneToOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_suppliers_contactperson_id",
                table: "suppliers");

            migrationBuilder.CreateIndex(
                name: "IX_suppliers_contactperson_id",
                table: "suppliers",
                column: "contactperson_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_suppliers_contactperson_id",
                table: "suppliers");

            migrationBuilder.CreateIndex(
                name: "IX_suppliers_contactperson_id",
                table: "suppliers",
                column: "contactperson_id");
        }
    }
}
