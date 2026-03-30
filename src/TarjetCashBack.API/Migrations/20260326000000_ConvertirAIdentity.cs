using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TarjetCashBack.API.Migrations
{
    /// <inheritdoc />
    public partial class ConvertirAIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Drop FK constraints
            migrationBuilder.Sql("ALTER TABLE [Usuarios] DROP CONSTRAINT [FK_Usuarios_Negocios_NegocioId]");
            migrationBuilder.Sql("ALTER TABLE [Transacciones] DROP CONSTRAINT [FK_Transacciones_Usuarios_UsuarioId]");
            migrationBuilder.Sql("ALTER TABLE [SaldoDetalle] DROP CONSTRAINT [FK_SaldoDetalle_Usuarios_UsuarioId]");
            migrationBuilder.Sql("ALTER TABLE [SaldoDetalle] DROP CONSTRAINT [FK_SaldoDetalle_Transacciones_TransaccionId]");

            // 2. Drop indexes
            migrationBuilder.Sql("DROP INDEX [IX_Usuarios_NegocioId] ON [Usuarios]");
            migrationBuilder.Sql("DROP INDEX [IX_Transacciones_UsuarioId] ON [Transacciones]");
            migrationBuilder.Sql("DROP INDEX [IX_Transacciones_TransaccionNoReferen] ON [Transacciones]");
            migrationBuilder.Sql("DROP INDEX [IX_SaldoDetalle_UsuarioId] ON [SaldoDetalle]");
            migrationBuilder.Sql("DROP INDEX [IX_SaldoDetalle_TransaccionId] ON [SaldoDetalle]");

            // 3. Drop sequences
            migrationBuilder.Sql("DROP SEQUENCE [seq_NegocioId]");
            migrationBuilder.Sql("DROP SEQUENCE [seq_UsuarioId]");
            migrationBuilder.Sql("DROP SEQUENCE [seq_TransaccionId]");
            migrationBuilder.Sql("DROP SEQUENCE [seq_SaldoDetId]");

            // 4. Convert Negocios to IDENTITY
            migrationBuilder.Sql(@"
                CREATE TABLE [Negocios_new] (
                    [NegocioId]            decimal(16,0)   IDENTITY(1,1) NOT NULL,
                    [NegocioNombre]        nvarchar(60)    NOT NULL,
                    [NegocioApellidos]     nvarchar(100)   NULL,
                    [NegocioDesc]          nvarchar(100)   NULL,
                    [NegocioTipo]          nchar(1)        NOT NULL,
                    [NegocioModo]          nvarchar(3)     NOT NULL,
                    [NegocioActivo]        smallint        NOT NULL,
                    [NegocioMiembro]       datetime2       NOT NULL,
                    [NegocioIdTarjet]      decimal(16,0)   NOT NULL,
                    [ReglasAcumulable]     bit             NOT NULL,
                    [NegocioVigencia]      datetime2       NULL,
                    [NegocioImagenUrl]     nvarchar(250)   NULL,
                    [NegocioIconoSellosUrl] nvarchar(250)  NULL,
                    [NegocioColor1]        nvarchar(40)    NULL,
                    [NegocioColor2]        nvarchar(40)    NULL,
                    [ReglasObservaciones]  nvarchar(MAX)   NULL,
                    CONSTRAINT [PK_Negocios_new] PRIMARY KEY ([NegocioId])
                )");
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [Negocios_new] ON;
                INSERT INTO [Negocios_new] ([NegocioId],[NegocioNombre],[NegocioApellidos],[NegocioDesc],[NegocioTipo],[NegocioModo],[NegocioActivo],[NegocioMiembro],[NegocioIdTarjet],[ReglasAcumulable],[NegocioVigencia],[NegocioImagenUrl],[NegocioIconoSellosUrl],[NegocioColor1],[NegocioColor2],[ReglasObservaciones])
                SELECT [NegocioId],[NegocioNombre],[NegocioApellidos],[NegocioDesc],[NegocioTipo],[NegocioModo],[NegocioActivo],[NegocioMiembro],[NegocioIdTarjet],[ReglasAcumulable],[NegocioVigencia],[NegocioImagenUrl],[NegocioIconoSellosUrl],[NegocioColor1],[NegocioColor2],[ReglasObservaciones] FROM [Negocios];
                SET IDENTITY_INSERT [Negocios_new] OFF");
            migrationBuilder.Sql("DROP TABLE [Negocios]");
            migrationBuilder.Sql("EXEC sp_rename N'Negocios_new', N'Negocios'");
            migrationBuilder.Sql("EXEC sp_rename N'PK_Negocios_new', N'PK_Negocios', N'OBJECT'");

            // 5. Convert Usuarios to IDENTITY
            migrationBuilder.Sql(@"
                CREATE TABLE [Usuarios_new] (
                    [UsuarioId]            decimal(16,0)   IDENTITY(1,1) NOT NULL,
                    [NegocioId]            decimal(16,0)   NOT NULL,
                    [Titular]              smallint        NOT NULL,
                    [IdTitular]            decimal(16,0)   NULL,
                    [UsuarioNombre]        nvarchar(150)   NOT NULL,
                    [UsuarioApellido]      nvarchar(70)    NULL,
                    [UsuarioRol]           nvarchar(5)     NULL,
                    [UsuarioTelefono]      nchar(20)       NULL,
                    [UsuarioPass]          nvarchar(60)    NULL,
                    [UsuarioMiembroDesde]  datetime2       NOT NULL,
                    [UsuarioActivo]        smallint        NOT NULL,
                    [UsuarioUltLogin]      datetime2       NULL,
                    [UsuarioCorreo]        nvarchar(100)   NULL,
                    [MontoDisponible]      decimal(10,0)   NOT NULL,
                    [MontoUtilizado]       decimal(10,0)   NOT NULL,
                    [MontoAcumulados]      decimal(10,0)   NOT NULL,
                    [MontoDetCount]        smallint        NOT NULL,
                    [UsuarioFechaNacimiento] date          NULL,
                    CONSTRAINT [PK_Usuarios_new] PRIMARY KEY ([UsuarioId])
                )");
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [Usuarios_new] ON;
                INSERT INTO [Usuarios_new] ([UsuarioId],[NegocioId],[Titular],[IdTitular],[UsuarioNombre],[UsuarioApellido],[UsuarioRol],[UsuarioTelefono],[UsuarioPass],[UsuarioMiembroDesde],[UsuarioActivo],[UsuarioUltLogin],[UsuarioCorreo],[MontoDisponible],[MontoUtilizado],[MontoAcumulados],[MontoDetCount],[UsuarioFechaNacimiento])
                SELECT [UsuarioId],[NegocioId],[Titular],[IdTitular],[UsuarioNombre],[UsuarioApellido],[UsuarioRol],[UsuarioTelefono],[UsuarioPass],[UsuarioMiembroDesde],[UsuarioActivo],[UsuarioUltLogin],[UsuarioCorreo],[MontoDisponible],[MontoUtilizado],[MontoAcumulados],[MontoDetCount],[UsuarioFechaNacimiento] FROM [Usuarios];
                SET IDENTITY_INSERT [Usuarios_new] OFF");
            migrationBuilder.Sql("DROP TABLE [Usuarios]");
            migrationBuilder.Sql("EXEC sp_rename N'Usuarios_new', N'Usuarios'");
            migrationBuilder.Sql("EXEC sp_rename N'PK_Usuarios_new', N'PK_Usuarios', N'OBJECT'");

            // 6. Convert Transacciones to IDENTITY
            migrationBuilder.Sql(@"
                CREATE TABLE [Transacciones_new] (
                    [TransaccionId]        decimal(16,0)   IDENTITY(1,1) NOT NULL,
                    [UsuarioId]            decimal(16,0)   NOT NULL,
                    [TransaccionTipo]      nchar(1)        NOT NULL,
                    [TransaccionCant]      decimal(10,2)   NULL,
                    [TransaccionFecha]     datetime2       NOT NULL,
                    [TransaccionImporte]   money           NOT NULL,
                    [TransaccionNoReferen] nvarchar(100)   NULL,
                    [TransaccionRefCanje]  nvarchar(20)    NULL,
                    [TransaccionFolioTick] nvarchar(20)    NULL,
                    [TransaccionSucursal]  nvarchar(10)    NULL,
                    [TransaccionUtil]      nchar(1)        NULL,
                    CONSTRAINT [PK_Transacciones_new] PRIMARY KEY ([TransaccionId])
                )");
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [Transacciones_new] ON;
                INSERT INTO [Transacciones_new] ([TransaccionId],[UsuarioId],[TransaccionTipo],[TransaccionCant],[TransaccionFecha],[TransaccionImporte],[TransaccionNoReferen],[TransaccionRefCanje],[TransaccionFolioTick],[TransaccionSucursal],[TransaccionUtil])
                SELECT [TransaccionId],[UsuarioId],[TransaccionTipo],[TransaccionCant],[TransaccionFecha],[TransaccionImporte],[TransaccionNoReferen],[TransaccionRefCanje],[TransaccionFolioTick],[TransaccionSucursal],[TransaccionUtil] FROM [Transacciones];
                SET IDENTITY_INSERT [Transacciones_new] OFF");
            migrationBuilder.Sql("DROP TABLE [Transacciones]");
            migrationBuilder.Sql("EXEC sp_rename N'Transacciones_new', N'Transacciones'");
            migrationBuilder.Sql("EXEC sp_rename N'PK_Transacciones_new', N'PK_Transacciones', N'OBJECT'");

            // 7. Convert SaldoDetalle to IDENTITY
            migrationBuilder.Sql(@"
                CREATE TABLE [SaldoDetalle_new] (
                    [SaldoDetId]           decimal(16,0)   IDENTITY(1,1) NOT NULL,
                    [UsuarioId]            decimal(16,0)   NOT NULL,
                    [TransaccionId]        decimal(16,0)   NOT NULL,
                    [SaldoDetAsignado]     decimal(10,0)   NOT NULL,
                    [SaldoDetConsumido]    decimal(10,0)   NOT NULL,
                    [SaldoDetFecha]        datetime2       NOT NULL,
                    CONSTRAINT [PK_SaldoDetalle_new] PRIMARY KEY ([SaldoDetId])
                )");
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [SaldoDetalle_new] ON;
                INSERT INTO [SaldoDetalle_new] ([SaldoDetId],[UsuarioId],[TransaccionId],[SaldoDetAsignado],[SaldoDetConsumido],[SaldoDetFecha])
                SELECT [SaldoDetId],[UsuarioId],[TransaccionId],[SaldoDetAsignado],[SaldoDetConsumido],[SaldoDetFecha] FROM [SaldoDetalle];
                SET IDENTITY_INSERT [SaldoDetalle_new] OFF");
            migrationBuilder.Sql("DROP TABLE [SaldoDetalle]");
            migrationBuilder.Sql("EXEC sp_rename N'SaldoDetalle_new', N'SaldoDetalle'");
            migrationBuilder.Sql("EXEC sp_rename N'PK_SaldoDetalle_new', N'PK_SaldoDetalle', N'OBJECT'");

            // 8. Recreate FK constraints
            migrationBuilder.Sql("ALTER TABLE [Usuarios] ADD CONSTRAINT [FK_Usuarios_Negocios_NegocioId] FOREIGN KEY ([NegocioId]) REFERENCES [Negocios] ([NegocioId]) ON DELETE CASCADE");
            migrationBuilder.Sql("ALTER TABLE [Transacciones] ADD CONSTRAINT [FK_Transacciones_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([UsuarioId]) ON DELETE CASCADE");
            migrationBuilder.Sql("ALTER TABLE [SaldoDetalle] ADD CONSTRAINT [FK_SaldoDetalle_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([UsuarioId])");
            migrationBuilder.Sql("ALTER TABLE [SaldoDetalle] ADD CONSTRAINT [FK_SaldoDetalle_Transacciones_TransaccionId] FOREIGN KEY ([TransaccionId]) REFERENCES [Transacciones] ([TransaccionId]) ON DELETE CASCADE");

            // 9. Recreate indexes
            migrationBuilder.Sql("CREATE INDEX [IX_Usuarios_NegocioId] ON [Usuarios] ([NegocioId])");
            migrationBuilder.Sql("CREATE INDEX [IX_Transacciones_UsuarioId] ON [Transacciones] ([UsuarioId])");
            migrationBuilder.Sql("CREATE UNIQUE INDEX [IX_Transacciones_TransaccionNoReferen] ON [Transacciones] ([TransaccionNoReferen]) WHERE [TransaccionNoReferen] IS NOT NULL");
            migrationBuilder.Sql("CREATE INDEX [IX_SaldoDetalle_UsuarioId] ON [SaldoDetalle] ([UsuarioId])");
            migrationBuilder.Sql("CREATE INDEX [IX_SaldoDetalle_TransaccionId] ON [SaldoDetalle] ([TransaccionId])");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Recreate sequences
            migrationBuilder.Sql("CREATE SEQUENCE [seq_NegocioId] AS bigint START WITH 1 INCREMENT BY 1");
            migrationBuilder.Sql("CREATE SEQUENCE [seq_UsuarioId] AS bigint START WITH 1 INCREMENT BY 1");
            migrationBuilder.Sql("CREATE SEQUENCE [seq_TransaccionId] AS bigint START WITH 1 INCREMENT BY 1");
            migrationBuilder.Sql("CREATE SEQUENCE [seq_SaldoDetId] AS bigint START WITH 1 INCREMENT BY 1");
        }
    }
}
