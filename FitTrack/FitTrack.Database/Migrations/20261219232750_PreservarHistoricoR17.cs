using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitTrack.Database.Migrations
{
    /// <inheritdoc />
    public partial class PreservarHistoricoR17 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExecucaoWorkouts_Workouts_WorkoutId",
                table: "ExecucaoWorkouts");

            migrationBuilder.AlterColumn<int>(
                name: "WorkoutId",
                table: "ExecucaoWorkouts",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_ExecucaoWorkouts_Workouts_WorkoutId",
                table: "ExecucaoWorkouts",
                column: "WorkoutId",
                principalTable: "Workouts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExecucaoWorkouts_Workouts_WorkoutId",
                table: "ExecucaoWorkouts");

            migrationBuilder.AlterColumn<int>(
                name: "WorkoutId",
                table: "ExecucaoWorkouts",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ExecucaoWorkouts_Workouts_WorkoutId",
                table: "ExecucaoWorkouts",
                column: "WorkoutId",
                principalTable: "Workouts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
