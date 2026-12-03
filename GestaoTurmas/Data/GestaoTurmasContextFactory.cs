using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using MySql.EntityFrameworkCore.Extensions;

namespace GestaoTurmas.Data;

// Usada pelas ferramentas do EF Core para criar migrations sem iniciar o servidor web.
public class GestaoTurmasContextFactory : IDesignTimeDbContextFactory<GestaoTurmasContext>
{
    public GestaoTurmasContext CreateDbContext(string[] args)
    {
        var diretorio = new DirectoryInfo(Directory.GetCurrentDirectory());
        string? arquivoConfiguracao = null;

        // Procura o arquivo no diretório atual e nos diretórios superiores.
        while (diretorio is not null && arquivoConfiguracao is null)
        {
            var direto = Path.Combine(diretorio.FullName, "appsettings.json");
            var dentroDoProjeto = Path.Combine(diretorio.FullName, "GestaoTurmas", "appsettings.json");

            if (File.Exists(direto)) arquivoConfiguracao = direto;
            else if (File.Exists(dentroDoProjeto)) arquivoConfiguracao = dentroDoProjeto;
            else diretorio = diretorio.Parent;
        }

        if (arquivoConfiguracao is null)
        {
            throw new FileNotFoundException("Não foi possível localizar o appsettings.json do projeto a partir da pasta atual.");
        }

        var configuration = new ConfigurationBuilder()
            .AddJsonFile(arquivoConfiguracao, optional: false)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("A conexão DefaultConnection não foi configurada.");

        var options = new DbContextOptionsBuilder<GestaoTurmasContext>()
            .UseMySQL(connectionString)
            .Options;

        return new GestaoTurmasContext(options);
    }
}
