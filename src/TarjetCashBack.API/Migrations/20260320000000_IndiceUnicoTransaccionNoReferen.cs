using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TarjetCashBack.API.Migrations
{
    /// <inheritdoc />
    public partial class IndiceUnicoTransaccionNoReferen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Transacciones_TransaccionNoReferen",
                table: "Transacciones",
                column: "TransaccionNoReferen",
                unique: true,
                filter: "[TransaccionNoReferen] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transacciones_TransaccionNoReferen",
                table: "Transacciones");
        }
    }
}
