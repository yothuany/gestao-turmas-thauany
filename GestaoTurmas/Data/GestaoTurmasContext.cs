using GestaoTurmas.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoTurmas.Data;

public class GestaoTurmasContext(DbContextOptions<GestaoTurmasContext> options) : DbContext(options)
{
    public DbSet<Professor> Professores => Set<Professor>();
    public DbSet<Turma> Turmas => Set<Turma>();
    public DbSet<Aluno> Alunos => Set<Aluno>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {6
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Professor>(entity =>
        {
            entity.ToTable("Professores");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Email).HasMaxLength(150).IsRequired();
            entity.Property(p => p.AreaAtuacao).HasMaxLength(80).IsRequired();
            entity.HasIndex(p => p.Email).IsUnique();
        });

        modelBuilder.Entity<Turma>(entity =>
        {
            entity.ToTable("Turmas");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Nome).HasMaxLength(60).IsRequired();
            entity.Property(t => t.Codigo).HasMaxLength(12).IsRequired();
            entity.Property(t => t.Serie).HasMaxLength(30).IsRequired();
            entity.Property(t => t.Turno).HasMaxLength(20).IsRequired();
            entity.HasIndex(t => t.Codigo).IsUnique();
        });

        // Relacionamento muitos-para-muitos: um professor pode atuar em várias turmas,
        // e uma turma pode ter vários professores. O EF Core cria a tabela de junção.
        modelBuilder.Entity<Professor>()
            .HasMany(p => p.Turmas)
            .WithMany(t => t.Professores)
            .UsingEntity<Dictionary<string, object>>(
                "ProfessorTurma",
                right => right.HasOne<Turma>()
                    .WithMany()
                    .HasForeignKey("TurmaId")
                    .OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<Professor>()
                    .WithMany()
                    .HasForeignKey("ProfessorId")
                    .OnDelete(DeleteBehavior.Cascade),
                join =>
                {
                    join.ToTable("ProfessorTurma");
                    join.HasKey("ProfessorId", "TurmaId");
                });

        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.ToTable("Alunos");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Nome).HasMaxLength(100).IsRequired();
            entity.Property(a => a.Email).HasMaxLength(150).IsRequired();
            entity.HasOne(a => a.Turma)
                .WithMany(t => t.Alunos)
                .HasForeignKey(a => a.TurmaId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
