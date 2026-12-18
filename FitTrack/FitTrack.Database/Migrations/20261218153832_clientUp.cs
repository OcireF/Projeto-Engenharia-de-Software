using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitTrack.Database.Migrations
{
    /// <inheritdoc />
    public partial class clientUp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExecucaoWorkout_AspNetUsers_ClienteId",
                table: "ExecucaoWorkout");

            migrationBuilder.DropForeignKey(
                name: "FK_ExecucaoWorkout_Workout_WorkoutId",
                table: "ExecucaoWorkout");

            migrationBuilder.DropForeignKey(
                name: "FK_ExercicioWorkout_Exercicios_ExercicioId",
                table: "ExercicioWorkout");

            migrationBuilder.DropForeignKey(
                name: "FK_ExercicioWorkout_Workout_WorkoutId",
                table: "ExercicioWorkout");

            migrationBuilder.DropForeignKey(
                name: "FK_Inscricao_AspNetUsers_ClienteId",
                table: "Inscricao");

            migrationBuilder.DropForeignKey(
                name: "FK_Inscricao_AspNetUsers_PersonalTrainerId",
                table: "Inscricao");

            migrationBuilder.DropForeignKey(
                name: "FK_Objetivo_AspNetUsers_ClienteId",
                table: "Objetivo");

            migrationBuilder.DropForeignKey(
                name: "FK_Workout_AspNetUsers_PersonalTrainerId",
                table: "Workout");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Workout",
                table: "Workout");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Objetivo",
                table: "Objetivo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Inscricao",
                table: "Inscricao");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ExercicioWorkout",
                table: "ExercicioWorkout");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ExecucaoWorkout",
                table: "ExecucaoWorkout");

            migrationBuilder.RenameTable(
                name: "Workout",
                newName: "Workouts");

            migrationBuilder.RenameTable(
                name: "Objetivo",
                newName: "Objetivos");

            migrationBuilder.RenameTable(
                name: "Inscricao",
                newName: "Inscricoes");

            migrationBuilder.RenameTable(
                name: "ExercicioWorkout",
                newName: "ExercicioWorkouts");

            migrationBuilder.RenameTable(
                name: "ExecucaoWorkout",
                newName: "ExecucaoWorkouts");

            migrationBuilder.RenameIndex(
                name: "IX_Workout_PersonalTrainerId",
                table: "Workouts",
                newName: "IX_Workouts_PersonalTrainerId");

            migrationBuilder.RenameIndex(
                name: "IX_Objetivo_ClienteId",
                table: "Objetivos",
                newName: "IX_Objetivos_ClienteId");

            migrationBuilder.RenameIndex(
                name: "IX_Inscricao_PersonalTrainerId",
                table: "Inscricoes",
                newName: "IX_Inscricoes_PersonalTrainerId");

            migrationBuilder.RenameIndex(
                name: "IX_Inscricao_ClienteId",
                table: "Inscricoes",
                newName: "IX_Inscricoes_ClienteId");

            migrationBuilder.RenameIndex(
                name: "IX_ExercicioWorkout_WorkoutId_Ordem",
                table: "ExercicioWorkouts",
                newName: "IX_ExercicioWorkouts_WorkoutId_Ordem");

            migrationBuilder.RenameIndex(
                name: "IX_ExercicioWorkout_ExercicioId",
                table: "ExercicioWorkouts",
                newName: "IX_ExercicioWorkouts_ExercicioId");

            migrationBuilder.RenameIndex(
                name: "IX_ExecucaoWorkout_WorkoutId",
                table: "ExecucaoWorkouts",
                newName: "IX_ExecucaoWorkouts_WorkoutId");

            migrationBuilder.RenameIndex(
                name: "IX_ExecucaoWorkout_ClienteId",
                table: "ExecucaoWorkouts",
                newName: "IX_ExecucaoWorkouts_ClienteId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Workouts",
                table: "Workouts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Objetivos",
                table: "Objetivos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Inscricoes",
                table: "Inscricoes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExercicioWorkouts",
                table: "ExercicioWorkouts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExecucaoWorkouts",
                table: "ExecucaoWorkouts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ExecucaoWorkouts_AspNetUsers_ClienteId",
                table: "ExecucaoWorkouts",
                column: "ClienteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExecucaoWorkouts_Workouts_WorkoutId",
                table: "ExecucaoWorkouts",
                column: "WorkoutId",
                principalTable: "Workouts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExercicioWorkouts_Exercicios_ExercicioId",
                table: "ExercicioWorkouts",
                column: "ExercicioId",
                principalTable: "Exercicios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExercicioWorkouts_Workouts_WorkoutId",
                table: "ExercicioWorkouts",
                column: "WorkoutId",
                principalTable: "Workouts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Inscricoes_AspNetUsers_ClienteId",
                table: "Inscricoes",
                column: "ClienteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Inscricoes_AspNetUsers_PersonalTrainerId",
                table: "Inscricoes",
                column: "PersonalTrainerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Objetivos_AspNetUsers_ClienteId",
                table: "Objetivos",
                column: "ClienteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Workouts_AspNetUsers_PersonalTrainerId",
                table: "Workouts",
                column: "PersonalTrainerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExecucaoWorkouts_AspNetUsers_ClienteId",
                table: "ExecucaoWorkouts");

            migrationBuilder.DropForeignKey(
                name: "FK_ExecucaoWorkouts_Workouts_WorkoutId",
                table: "ExecucaoWorkouts");

            migrationBuilder.DropForeignKey(
                name: "FK_ExercicioWorkouts_Exercicios_ExercicioId",
                table: "ExercicioWorkouts");

            migrationBuilder.DropForeignKey(
                name: "FK_ExercicioWorkouts_Workouts_WorkoutId",
                table: "ExercicioWorkouts");

            migrationBuilder.DropForeignKey(
                name: "FK_Inscricoes_AspNetUsers_ClienteId",
                table: "Inscricoes");

            migrationBuilder.DropForeignKey(
                name: "FK_Inscricoes_AspNetUsers_PersonalTrainerId",
                table: "Inscricoes");

            migrationBuilder.DropForeignKey(
                name: "FK_Objetivos_AspNetUsers_ClienteId",
                table: "Objetivos");

            migrationBuilder.DropForeignKey(
                name: "FK_Workouts_AspNetUsers_PersonalTrainerId",
                table: "Workouts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Workouts",
                table: "Workouts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Objetivos",
                table: "Objetivos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Inscricoes",
                table: "Inscricoes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ExercicioWorkouts",
                table: "ExercicioWorkouts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ExecucaoWorkouts",
                table: "ExecucaoWorkouts");

            migrationBuilder.RenameTable(
                name: "Workouts",
                newName: "Workout");

            migrationBuilder.RenameTable(
                name: "Objetivos",
                newName: "Objetivo");

            migrationBuilder.RenameTable(
                name: "Inscricoes",
                newName: "Inscricao");

            migrationBuilder.RenameTable(
                name: "ExercicioWorkouts",
                newName: "ExercicioWorkout");

            migrationBuilder.RenameTable(
                name: "ExecucaoWorkouts",
                newName: "ExecucaoWorkout");

            migrationBuilder.RenameIndex(
                name: "IX_Workouts_PersonalTrainerId",
                table: "Workout",
                newName: "IX_Workout_PersonalTrainerId");

            migrationBuilder.RenameIndex(
                name: "IX_Objetivos_ClienteId",
                table: "Objetivo",
                newName: "IX_Objetivo_ClienteId");

            migrationBuilder.RenameIndex(
                name: "IX_Inscricoes_PersonalTrainerId",
                table: "Inscricao",
                newName: "IX_Inscricao_PersonalTrainerId");

            migrationBuilder.RenameIndex(
                name: "IX_Inscricoes_ClienteId",
                table: "Inscricao",
                newName: "IX_Inscricao_ClienteId");

            migrationBuilder.RenameIndex(
                name: "IX_ExercicioWorkouts_WorkoutId_Ordem",
                table: "ExercicioWorkout",
                newName: "IX_ExercicioWorkout_WorkoutId_Ordem");

            migrationBuilder.RenameIndex(
                name: "IX_ExercicioWorkouts_ExercicioId",
                table: "ExercicioWorkout",
                newName: "IX_ExercicioWorkout_ExercicioId");

            migrationBuilder.RenameIndex(
                name: "IX_ExecucaoWorkouts_WorkoutId",
                table: "ExecucaoWorkout",
                newName: "IX_ExecucaoWorkout_WorkoutId");

            migrationBuilder.RenameIndex(
                name: "IX_ExecucaoWorkouts_ClienteId",
                table: "ExecucaoWorkout",
                newName: "IX_ExecucaoWorkout_ClienteId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Workout",
                table: "Workout",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Objetivo",
                table: "Objetivo",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Inscricao",
                table: "Inscricao",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExercicioWorkout",
                table: "ExercicioWorkout",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExecucaoWorkout",
                table: "ExecucaoWorkout",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ExecucaoWorkout_AspNetUsers_ClienteId",
                table: "ExecucaoWorkout",
                column: "ClienteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExecucaoWorkout_Workout_WorkoutId",
                table: "ExecucaoWorkout",
                column: "WorkoutId",
                principalTable: "Workout",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExercicioWorkout_Exercicios_ExercicioId",
                table: "ExercicioWorkout",
                column: "ExercicioId",
                principalTable: "Exercicios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExercicioWorkout_Workout_WorkoutId",
                table: "ExercicioWorkout",
                column: "WorkoutId",
                principalTable: "Workout",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Inscricao_AspNetUsers_ClienteId",
                table: "Inscricao",
                column: "ClienteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Inscricao_AspNetUsers_PersonalTrainerId",
                table: "Inscricao",
                column: "PersonalTrainerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Objetivo_AspNetUsers_ClienteId",
                table: "Objetivo",
                column: "ClienteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Workout_AspNetUsers_PersonalTrainerId",
                table: "Workout",
                column: "PersonalTrainerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
