using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TarjetCashBack.API.Migrations
{
    /// <inheritdoc />
    public partial class AgregarSecuenciaNegocio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE SEQUENCE seq_NegocioId AS bigint START WITH 1 INCREMENT BY 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP SEQUENCE IF EXISTS seq_NegocioId;");
        }
    }
}
