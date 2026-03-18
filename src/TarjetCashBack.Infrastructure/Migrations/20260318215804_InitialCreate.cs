using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TarjetCashBack.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Negocios",
                columns: table => new
                {
                    NegocioId = table.Column<decimal>(type: "decimal(16,0)", nullable: false),
                    NegocioIdTarjet = table.Column<decimal>(type: "decimal(16,0)", nullable: false),
                    NegocioDesc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NegocioNombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    NegocioApellidos = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NegocioMiembro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NegocioActivo = table.Column<short>(type: "smallint", nullable: false),
                    NegocioTipo = table.Column<string>(type: "nchar(1)", nullable: false),
                    NegocioVigencia = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NegocioImagenUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    NegocioIconoSellosUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    NegocioColor1 = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    NegocioColor2 = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ReglasAcumulable = table.Column<bool>(type: "bit", nullable: false),
                    ReglasObservaciones = table.Column<string>(type: "nvarchar(MAX)", nullable: true),
                    NegocioModo = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Negocios", x => x.NegocioId);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    UsuarioId = table.Column<decimal>(type: "decimal(16,0)", nullable: false),
                    NegocioId = table.Column<decimal>(type: "decimal(16,0)", nullable: false),
                    Titular = table.Column<short>(type: "smallint", nullable: false),
                    IdTitular = table.Column<decimal>(type: "decimal(16,0)", nullable: true),
                    UsuarioNombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    UsuarioApellido = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: true),
                    UsuarioRol = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    UsuarioTelefono = table.Column<string>(type: "nchar(20)", nullable: true),
                    UsuarioPass = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    UsuarioMiembroDesde = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioActivo = table.Column<short>(type: "smallint", nullable: false),
                    UsuarioUltLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioCorreo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MontoDisponible = table.Column<decimal>(type: "decimal(10,0)", nullable: false),
                    MontoUtilizado = table.Column<decimal>(type: "decimal(10,0)", nullable: false),
                    MontoAcumulados = table.Column<decimal>(type: "decimal(10,0)", nullable: false),
                    MontoDetCount = table.Column<short>(type: "smallint", nullable: false),
                    UsuarioFechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.UsuarioId);
                    table.ForeignKey(
                        name: "FK_Usuarios_Negocios_NegocioId",
                        column: x => x.NegocioId,
                        principalTable: "Negocios",
                        principalColumn: "NegocioId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transacciones",
                columns: table => new
                {
                    TransaccionId = table.Column<decimal>(type: "decimal(16,0)", nullable: false),
                    UsuarioId = table.Column<decimal>(type: "decimal(16,0)", nullable: false),
                    TransaccionTipo = table.Column<string>(type: "nchar(1)", nullable: false),
                    TransaccionFecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransaccionImporte = table.Column<decimal>(type: "money", nullable: false),
                    TransaccionNoReferen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TransaccionUtil = table.Column<string>(type: "nchar(1)", nullable: true),
                    TransaccionRefCanje = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TransaccionFolioTick = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TransaccionSucursal = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transacciones", x => x.TransaccionId);
                    table.ForeignKey(
                        name: "FK_Transacciones_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SaldoDetalle",
                columns: table => new
                {
                    SaldoDetId = table.Column<decimal>(type: "decimal(16,0)", nullable: false),
                    UsuarioId = table.Column<decimal>(type: "decimal(16,0)", nullable: false),
                    TransaccionId = table.Column<decimal>(type: "decimal(16,0)", nullable: false),
                    SaldoDetAsignado = table.Column<decimal>(type: "decimal(10,0)", nullable: false),
                    SaldoDetConsumido = table.Column<decimal>(type: "decimal(10,0)", nullable: false),
                    SaldoDetFecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaldoDetalle", x => x.SaldoDetId);
                    table.ForeignKey(
                        name: "FK_SaldoDetalle_Transacciones_TransaccionId",
                        column: x => x.TransaccionId,
                        principalTable: "Transacciones",
                        principalColumn: "TransaccionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SaldoDetalle_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SaldoDetalle_TransaccionId",
                table: "SaldoDetalle",
                column: "TransaccionId");

            migrationBuilder.CreateIndex(
                name: "IX_SaldoDetalle_UsuarioId",
                table: "SaldoDetalle",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Transacciones_UsuarioId",
                table: "Transacciones",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_NegocioId",
                table: "Usuarios",
                column: "NegocioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaldoDetalle");

            migrationBuilder.DropTable(
                name: "Transacciones");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Negocios");
        }
    }
}
