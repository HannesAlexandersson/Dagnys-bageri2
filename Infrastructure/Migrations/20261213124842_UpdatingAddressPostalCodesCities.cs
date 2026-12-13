using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatingAddressPostalCodesCities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_suppliers_contactpersons_contactperson_id",
                table: "suppliers");

            migrationBuilder.AddForeignKey(
                name: "FK_suppliers_contactpersons_contactperson_id",
                table: "suppliers",
                column: "contactperson_id",
                principalTable: "contactpersons",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_suppliers_contactpersons_contactperson_id",
                table: "suppliers");

            migrationBuilder.AddForeignKey(
                name: "FK_suppliers_contactpersons_contactperson_id",
                table: "suppliers",
                column: "contactperson_id",
                principalTable: "contactpersons",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
