using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CookieCraft.BlazorDashboard.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarIngredientesYPasos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ---- Pasos: preservar datos existentes ----
            migrationBuilder.DropIndex(
                name: "IX_Pasos_RecetaId",
                table: "Pasos");

            migrationBuilder.RenameColumn(
                name: "NumeroPaso",
                table: "Pasos",
                newName: "Orden");

            migrationBuilder.AddColumn<string>(
                name: "Texto",
                table: "Pasos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            // Copia la instrucción anterior al nuevo campo Texto antes de eliminarla.
            migrationBuilder.Sql(
                "UPDATE [Pasos] SET [Texto] = LEFT([Instruccion], 500);");

            migrationBuilder.DropColumn(
                name: "Instruccion",
                table: "Pasos");

            migrationBuilder.CreateIndex(
                name: "IX_Pasos_RecetaId_Orden",
                table: "Pasos",
                columns: new[] { "RecetaId", "Orden" },
                unique: true);

            // ---- Ingredientes: convertir "200 g" -> Cantidad decimal + Unidad ----
            migrationBuilder.AddColumn<decimal>(
                name: "CantidadNueva",
                table: "Ingredientes",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Unidad",
                table: "Ingredientes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            // Intenta separar "<numero> <unidad>". Si no hay espacio, usa la cantidad completa y unidad "unidad".
            migrationBuilder.Sql(@"
UPDATE [Ingredientes]
SET
    [CantidadNueva] = ISNULL(TRY_CONVERT(decimal(10,2),
        CASE WHEN CHARINDEX(' ', LTRIM(RTRIM([Cantidad]))) > 0
             THEN LEFT(LTRIM(RTRIM([Cantidad])), CHARINDEX(' ', LTRIM(RTRIM([Cantidad]))) - 1)
             ELSE LTRIM(RTRIM([Cantidad]))
        END), 1),
    [Unidad] = CASE
        WHEN CHARINDEX(' ', LTRIM(RTRIM([Cantidad]))) > 0
            THEN LEFT(LTRIM(SUBSTRING(LTRIM(RTRIM([Cantidad])), CHARINDEX(' ', LTRIM(RTRIM([Cantidad]))) + 1, 50)), 20)
        ELSE 'unidad'
    END;
");

            migrationBuilder.DropColumn(
                name: "Cantidad",
                table: "Ingredientes");

            migrationBuilder.RenameColumn(
                name: "CantidadNueva",
                table: "Ingredientes",
                newName: "Cantidad");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pasos_RecetaId_Orden",
                table: "Pasos");

            migrationBuilder.RenameColumn(
                name: "Orden",
                table: "Pasos",
                newName: "NumeroPaso");

            migrationBuilder.AddColumn<string>(
                name: "Instruccion",
                table: "Pasos",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("UPDATE [Pasos] SET [Instruccion] = [Texto];");

            migrationBuilder.DropColumn(
                name: "Texto",
                table: "Pasos");

            migrationBuilder.CreateIndex(
                name: "IX_Pasos_RecetaId",
                table: "Pasos",
                column: "RecetaId");

            migrationBuilder.AddColumn<string>(
                name: "CantidadTexto",
                table: "Ingredientes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(@"
UPDATE [Ingredientes]
SET [CantidadTexto] = LEFT(CONCAT(CAST([Cantidad] AS varchar(20)), ' ', [Unidad]), 50);
");

            migrationBuilder.DropColumn(name: "Cantidad", table: "Ingredientes");
            migrationBuilder.DropColumn(name: "Unidad", table: "Ingredientes");

            migrationBuilder.RenameColumn(
                name: "CantidadTexto",
                table: "Ingredientes",
                newName: "Cantidad");
        }
    }
}
