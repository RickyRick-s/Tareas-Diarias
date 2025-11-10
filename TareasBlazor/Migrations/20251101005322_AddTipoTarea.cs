using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TareasBlazor.Migrations
{
    /// <inheritdoc />
    public partial class AddTipoTarea : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "fecha",
                table: "Tareas",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "TipoTareaId",
                table: "Tareas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposTarea",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposTarea", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tareas_TipoTareaId",
                table: "Tareas",
                column: "TipoTareaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tareas_TiposTarea_TipoTareaId",
                table: "Tareas",
                column: "TipoTareaId",
                principalTable: "TiposTarea",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tareas_TiposTarea_TipoTareaId",
                table: "Tareas");

            migrationBuilder.DropTable(
                name: "TiposTarea");

            migrationBuilder.DropIndex(
                name: "IX_Tareas_TipoTareaId",
                table: "Tareas");

            migrationBuilder.DropColumn(
                name: "TipoTareaId",
                table: "Tareas");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fecha",
                table: "Tareas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }
    }
}
