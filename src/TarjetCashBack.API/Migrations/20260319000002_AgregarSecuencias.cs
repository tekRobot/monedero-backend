using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TarjetCashBack.API.Migrations
{
    /// <inheritdoc />
    public partial class AgregarSecuencias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE SEQUENCE seq_UsuarioId     AS bigint START WITH 1 INCREMENT BY 1;");
            migrationBuilder.Sql("CREATE SEQUENCE seq_TransaccionId AS bigint START WITH 1 INCREMENT BY 1;");
            migrationBuilder.Sql("CREATE SEQUENCE seq_SaldoDetId    AS bigint START WITH 1 INCREMENT BY 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP SEQUENCE IF EXISTS seq_UsuarioId;");
            migrationBuilder.Sql("DROP SEQUENCE IF EXISTS seq_TransaccionId;");
            migrationBuilder.Sql("DROP SEQUENCE IF EXISTS seq_SaldoDetId;");
        }
    }
}
