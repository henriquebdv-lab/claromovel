using System.Net.Http.Json;
using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Xunit;

namespace EstacaoMovelClaro.Tests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"TestDb_{Guid.NewGuid()}";

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureLogging(logging =>
        {
            logging.ClearProviders();
        });

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
                options.ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });
        });

        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();
        Seed(db);

        return host;
    }

    private static void Seed(AppDbContext db)
    {
        if (db.Cidades.Any())
            return;

        var cidade = new Cidade
        {
            Codigo = "AAT",
            Nome = "Abatia"
        };
        db.Cidades.Add(cidade);
        db.SaveChanges();

        var estacao = new EstacaoEntrega
        {
            Nome = "AAT_C01",
            CidadeId = cidade.Id
        };
        db.EstacoesEntrega.Add(estacao);
        db.SaveChanges();
    }

}

public class PlanilhaIntegrationTests
{
    private static long GetEstacaoId(CustomWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!db.EstacoesEntrega.Any())
        {
            var cidade = new Cidade
            {
                Codigo = "AAT",
                Nome = "Abatia"
            };
            db.Cidades.Add(cidade);
            db.SaveChanges();

            var estacao = new EstacaoEntrega
            {
                Nome = "AAT_C01",
                CidadeId = cidade.Id
            };
            db.EstacoesEntrega.Add(estacao);
            db.SaveChanges();
        }

        return db.EstacoesEntrega.Select(e => e.Id).First();
    }

    private static async Task<long> GetEstacaoIdAsync(HttpClient client)
    {
        var resumo = await client.GetFromJsonAsync<List<PlanilhaResumoCidadeDto>>("/api/planilha/resumo");
        var estacao = resumo!
            .SelectMany(c => c.EstacoesEntrega)
            .First();
        return estacao.Id;
    }

    [Fact]
    public async Task CreateLinha_WithOnlyPortaAndIp_ReturnsSuccess()
    {
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var estacaoId = GetEstacaoId(factory);

        var payload = new
        {
            estacaoEntregaId = estacaoId,
            porta = "Gi0/1",
            ip = "1.1.1.1"
        };

        var response = await client.PostAsJsonAsync("/api/planilha/linha", payload);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PlanilhaLinhaDto>();
        Assert.NotNull(result);
        Assert.Equal("Gi0/1", result!.Porta);
        Assert.Equal("1.1.1.1", result.Ip);
        Assert.Equal("1", result.Posicao);
    }

    [Fact]
    public async Task CreateLinha_MissingPortaOrIp_ReturnsBadRequest()
    {
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        var estacaoId = GetEstacaoId(factory);

        var missingPorta = new { estacaoEntregaId = estacaoId, ip = "1.1.1.1" };
        var missingIp = new { estacaoEntregaId = estacaoId, porta = "Gi0/2" };

        var resp1 = await client.PostAsJsonAsync("/api/planilha/linha", missingPorta);
        var resp2 = await client.PostAsJsonAsync("/api/planilha/linha", missingIp);

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, resp1.StatusCode);
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, resp2.StatusCode);
    }

    [Fact]
    public async Task CreateLinha_AutoIncrementsPosicao_PerEstacao()
    {
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        var estacaoId = GetEstacaoId(factory);

        var payload1 = new { estacaoEntregaId = estacaoId, porta = "Gi0/1", ip = "1.1.1.1" };
        var payload2 = new { estacaoEntregaId = estacaoId, porta = "Gi0/2", ip = "2.2.2.2" };

        var r1 = await client.PostAsJsonAsync("/api/planilha/linha", payload1);
        var r2 = await client.PostAsJsonAsync("/api/planilha/linha", payload2);

        r1.EnsureSuccessStatusCode();
        r2.EnsureSuccessStatusCode();

        var planilha = await client.GetFromJsonAsync<PlanilhaEstacaoEntregaDto>($"/api/planilha/estacao-entrega/{estacaoId}");
        var posicoes = planilha!.Linhas.Select(l => l.Posicao).ToList();

        Assert.Contains("1", posicoes);
        Assert.Contains("2", posicoes);
    }

    [Fact]
    public async Task CreateLinha_AllowsMultipleLinesSameEstacao()
    {
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        var estacaoId = GetEstacaoId(factory);

        var payload1 = new { estacaoEntregaId = estacaoId, porta = "Gi0/1", ip = "1.1.1.1" };
        var payload2 = new { estacaoEntregaId = estacaoId, porta = "Gi0/2", ip = "2.2.2.2" };

        await client.PostAsJsonAsync("/api/planilha/linha", payload1);
        await client.PostAsJsonAsync("/api/planilha/linha", payload2);

        var planilha = await client.GetFromJsonAsync<PlanilhaEstacaoEntregaDto>($"/api/planilha/estacao-entrega/{estacaoId}");
        Assert.Equal(2, planilha!.Linhas.Count);
    }

    [Fact]
    public async Task DeleteLinha_ReorganizesPosicao()
    {
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        var estacaoId = GetEstacaoId(factory);

        var payload1 = new { estacaoEntregaId = estacaoId, porta = "Gi0/1", ip = "1.1.1.1" };
        var payload2 = new { estacaoEntregaId = estacaoId, porta = "Gi0/2", ip = "2.2.2.2" };

        var r1 = await client.PostAsJsonAsync("/api/planilha/linha", payload1);
        var r2 = await client.PostAsJsonAsync("/api/planilha/linha", payload2);

        var linha1 = await r1.Content.ReadFromJsonAsync<PlanilhaLinhaDto>();
        var linha2 = await r2.Content.ReadFromJsonAsync<PlanilhaLinhaDto>();

        Assert.NotNull(linha1);
        Assert.NotNull(linha2);

        var delete = await client.DeleteAsync($"/api/designacoes/{linha1!.DesignacaoId}");
        delete.EnsureSuccessStatusCode();

        var planilha = await client.GetFromJsonAsync<PlanilhaEstacaoEntregaDto>($"/api/planilha/estacao-entrega/{estacaoId}");
        Assert.Single(planilha!.Linhas);
        Assert.Equal("1", planilha.Linhas[0].Posicao);
    }
}
