using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace GestaoTurmas.Migrations;

public partial class CriarEstruturaInicial : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Professores",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                Nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                AreaAtuacao = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Professores", x => x.Id);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Turmas",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                Nome = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false),
                Codigo = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                Serie = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                Turno = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                Capacidade = table.Column<int>(type: "int", nullable: false),
                AnoLetivo = table.Column<int>(type: "int", nullable: false),
                ProfessorId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Turmas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Turmas_Professores_ProfessorId",
                    column: x => x.ProfessorId,
                    principalTable: "Professores",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Alunos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                Nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                DataNascimento = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                TurmaId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Alunos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Alunos_Turmas_TurmaId",
                    column: x => x.TurmaId,
                    principalTable: "Turmas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_Professores_Email",
            table: "Professores",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Turmas_Codigo",
            table: "Turmas",
            column: "Codigo",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Turmas_ProfessorId",
            table: "Turmas",
            column: "ProfessorId");

        migrationBuilder.CreateIndex(
            name: "IX_Alunos_TurmaId",
            table: "Alunos",
            column: "TurmaId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Alunos");
        migrationBuilder.DropTable(name: "Turmas");
        migrationBuilder.DropTable(name: "Professores");
    }
}
