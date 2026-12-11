using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ESAD_CS_R72_M_08_Core_D003.Migrations;

/// <inheritdoc />
public partial class _20261211170259_ScritA : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Batches",
            columns: table => new
            {
                BatchId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BatchCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Batches", x => x.BatchId);
            });

        migrationBuilder.CreateTable(
            name: "Trainees",
            columns: table => new
            {
                TraineeId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TraineeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                TraineeContact = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                TraineeEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                BatchId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Trainees", x => x.TraineeId);
                table.ForeignKey(
                    name: "FK_Trainees_Batches_BatchId",
                    column: x => x.BatchId,
                    principalTable: "Batches",
                    principalColumn: "BatchId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Batches",
            columns: new[] { "BatchId", "BatchCode" },
            values: new object[,]
            {
                { 1, "ESAD-CS/PNTL-M/R72/01" },
                { 2, "NT/PNTL-M/R72/01" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Trainees_BatchId",
            table: "Trainees",
            column: "BatchId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Trainees");

        migrationBuilder.DropTable(
            name: "Batches");
    }
}
