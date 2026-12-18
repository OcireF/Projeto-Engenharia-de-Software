using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitTrack.Database.Migrations
{
    /// <inheritdoc />
    public partial class updateStateAccont : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "AspNetUsers"
                ALTER COLUMN "State" TYPE integer
                USING CASE
                    WHEN "State" = 'ativa' THEN 0
                    WHEN "State" = 'desativada' THEN 1
                    WHEN "State" = 'bloqueada' THEN 2
                    WHEN "State" = 'eliminada' THEN 3
                    ELSE 0
                END;
            """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "AspNetUsers"
                ALTER COLUMN "State" TYPE text
                USING CASE "State"
                    WHEN 0 THEN 'ativa'
                    WHEN 1 THEN 'desativada'
                    WHEN 2 THEN 'bloqueada'
                    WHEN 3 THEN 'eliminada'
                    ELSE 'ativa'
                END;
            """);
        }
    }
}
