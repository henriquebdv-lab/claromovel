using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IExcelImportService, ExcelImportService>();

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Aplica migrations automaticamente em ambiente de desenvolvimento
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();

        try
        {
            var baseDir = app.Environment.ContentRootPath;
            var flagCleanupDone = Path.Combine(baseDir, ".cleanup.done");
            var flagCleanupForce = Path.Combine(baseDir, ".cleanup.force");
            var flagImportOnce = Path.Combine(baseDir, ".import.once");
            var flagImportDone = Path.Combine(baseDir, ".import.done");

            void CleanupAll(AppDbContext dbContext)
            {
                var designacoes = dbContext.Designacoes.ToList();
                if (designacoes.Count > 0)
                {
                    dbContext.Designacoes.RemoveRange(designacoes);
                }

                var interfaces = dbContext.InterfacesPorta.ToList();
                if (interfaces.Count > 0)
                {
                    dbContext.InterfacesPorta.RemoveRange(interfaces);
                }

                var instancias = dbContext.InstanciasAcesso.ToList();
                if (instancias.Count > 0)
                {
                    dbContext.InstanciasAcesso.RemoveRange(instancias);
                }

                var estacoes = dbContext.EstacoesEntrega.ToList();
                if (estacoes.Count > 0)
                {
                    dbContext.EstacoesEntrega.RemoveRange(estacoes);
                }

                var cidades = dbContext.Cidades.ToList();
                if (cidades.Count > 0)
                {
                    dbContext.Cidades.RemoveRange(cidades);
                }
            }

            var shouldRunCleanup = File.Exists(flagCleanupForce) || File.Exists(flagImportOnce);

            if (File.Exists(flagCleanupForce))
            {
                CleanupAll(db);
                db.SaveChanges();

                var flagPastas = Path.Combine(baseDir, ".pastas.imported");
                var flagLista = Path.Combine(baseDir, ".lista_correta.imported");
                if (File.Exists(flagPastas))
                {
                    File.Delete(flagPastas);
                }
                if (File.Exists(flagLista))
                {
                    File.Delete(flagLista);
                }
                if (File.Exists(flagCleanupDone))
                {
                    File.Delete(flagCleanupDone);
                }
                if (File.Exists(flagImportDone))
                {
                    File.Delete(flagImportDone);
                }
                File.Delete(flagCleanupForce);

                app.Logger.LogInformation("Cleanup Force: limpeza completa executada.");
            }
            else if (shouldRunCleanup && !File.Exists(flagCleanupDone))
            {
                CleanupAll(db);
                db.SaveChanges();

                var flagPastas = Path.Combine(baseDir, ".pastas.imported");
                var flagLista = Path.Combine(baseDir, ".lista_correta.imported");
                if (File.Exists(flagPastas))
                {
                    File.Delete(flagPastas);
                }
                if (File.Exists(flagLista))
                {
                    File.Delete(flagLista);
                }

                File.WriteAllText(flagCleanupDone, $"Cleanup em {DateTime.UtcNow:O}");
                app.Logger.LogInformation("Cleanup Dev: limpeza completa executada.");
            }
        }
        catch (Exception ex)
        {
            app.Logger.LogError(ex, "Cleanup Dev: erro ao limpar dados para reimportacao");
        }

        // Importa somente quando .import.once existir (apenas em Development).
        var shouldImportOnce = File.Exists(Path.Combine(app.Environment.ContentRootPath, ".import.once"));
        if (shouldImportOnce)
        {
            // Importa cidades a partir do pastas.txt.
            try
            {
                var baseDir = app.Environment.ContentRootPath;
                var arquivoCidades = Path.Combine(baseDir, "pastas.txt");
                var flagImportado = Path.Combine(baseDir, ".pastas.imported");

                if (File.Exists(arquivoCidades))
                {
                    if (!File.Exists(flagImportado))
                    {
                        var linhas = ReadLinesAuto(arquivoCidades).ToList();
                        if (linhas.Count > 1)
                        {
                            var mapaCidades = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                            foreach (var linha in linhas.Skip(1))
                            {
                                var texto = linha?.Trim();
                                if (string.IsNullOrWhiteSpace(texto))
                                {
                                    continue;
                                }

                                var partes = texto.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                                if (partes.Length < 2)
                                {
                                    continue;
                                }

                                var codigo = partes[0].Trim().Trim('\uFEFF');
                                var nome = partes[1].Trim();

                                if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nome))
                                {
                                    continue;
                                }

                                if (nome.Equals("(Vazio)", StringComparison.OrdinalIgnoreCase))
                                {
                                    continue;
                                }

                                mapaCidades[codigo] = nome;
                            }

                            var totalInseridas = 0;
                            var totalAtualizadas = 0;

                            foreach (var kvp in mapaCidades)
                            {
                                var codigo = kvp.Key;
                                var nome = kvp.Value;

                                var existente = db.Cidades.FirstOrDefault(c => c.Codigo == codigo);
                                if (existente is null)
                                {
                                    db.Cidades.Add(new EstacaoMovelClaro.Models.Cidade
                                    {
                                        Codigo = codigo,
                                        Nome = nome
                                    });
                                    totalInseridas++;
                                }
                                else
                                {
                                    var nomeAtual = existente.Nome ?? string.Empty;
                                    var pareceQuebrado = nomeAtual.Contains('�') || nomeAtual.Contains("Ã") || nomeAtual.Contains("Â");
                                    if (pareceQuebrado || string.IsNullOrWhiteSpace(nomeAtual))
                                    {
                                        if (!string.Equals(nomeAtual, nome, StringComparison.Ordinal))
                                        {
                                            existente.Nome = nome;
                                            totalAtualizadas++;
                                        }
                                    }
                                }
                            }

                            if (totalInseridas > 0 || totalAtualizadas > 0)
                            {
                                db.SaveChanges();
                            }

                            File.WriteAllText(flagImportado, $"Importado em {DateTime.UtcNow:O}");
                            app.Logger.LogInformation(
                                "Import Dev: cidades processadas do pastas.txt, inseridas={Inseridas}, atualizadas={Atualizadas}",
                                totalInseridas, totalAtualizadas);
                        }
                        else
                        {
                            app.Logger.LogWarning("Import Dev: pastas.txt sem linhas suficientes para importar.");
                        }
                    }
                    else
                    {
                        app.Logger.LogInformation("Import Dev: pastas.txt ja importado, pulando.");
                    }
                }
                else
                {
                    app.Logger.LogWarning("Import Dev: pastas.txt nao encontrado em {Path}", arquivoCidades);
                }
            }
            catch (Exception ex)
            {
                app.Logger.LogError(ex, "Import Dev: erro ao importar cidades do pastas.txt");
            }

            // Importa estacoes de entrega a partir do lista_correta.txt.
            try
            {
                var baseDir = app.Environment.ContentRootPath;
                var arquivoEstacoes = Path.Combine(baseDir, "lista_correta.txt");
                var flagImportadoEstacoes = Path.Combine(baseDir, ".lista_correta.imported");

                if (File.Exists(arquivoEstacoes))
                {
                    if (!File.Exists(flagImportadoEstacoes))
                    {
                        var cidadesPorCodigo = db.Cidades.AsNoTracking().ToDictionary(c => c.Codigo, c => c.Id);
                        var estacoesExistentes = new HashSet<string>(
                            db.EstacoesEntrega.AsNoTracking().Select(e => e.Nome),
                            StringComparer.OrdinalIgnoreCase);

                        var linhas = ReadLinesAuto(arquivoEstacoes);
                        var totalImportadas = 0;

                        foreach (var linha in linhas)
                        {
                            var texto = linha?.Trim();
                            if (string.IsNullOrWhiteSpace(texto))
                            {
                                continue;
                            }

                            var tokens = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            if (tokens.Length < 3)
                            {
                                continue;
                            }

                            var codigoCidade = tokens[0].Trim().Trim('\uFEFF');
                            if (!cidadesPorCodigo.TryGetValue(codigoCidade, out var cidadeId))
                            {
                                continue;
                            }

                            var idxCodigoEstacao = Array.FindIndex(tokens, 1, t => t.StartsWith("PR", StringComparison.OrdinalIgnoreCase));
                            if (idxCodigoEstacao < 0)
                            {
                                continue;
                            }

                            var codigoEstacaoClaro = tokens[idxCodigoEstacao].Trim();
                            string codigoEstacaoEntrega;

                            if (idxCodigoEstacao + 1 < tokens.Length)
                            {
                                var candidato = tokens[idxCodigoEstacao + 1].Trim();
                                if (candidato.Equals("L2", StringComparison.OrdinalIgnoreCase)
                                    || candidato.Equals("L3", StringComparison.OrdinalIgnoreCase)
                                    || candidato.StartsWith("("))
                                {
                                    codigoEstacaoEntrega = codigoEstacaoClaro;
                                }
                                else
                                {
                                    codigoEstacaoEntrega = candidato;
                                }
                            }
                            else
                            {
                                codigoEstacaoEntrega = codigoEstacaoClaro;
                            }

                            if (string.IsNullOrWhiteSpace(codigoEstacaoEntrega))
                            {
                                continue;
                            }

                            if (estacoesExistentes.Contains(codigoEstacaoEntrega))
                            {
                                continue;
                            }

                            db.EstacoesEntrega.Add(new EstacaoMovelClaro.Models.EstacaoEntrega
                            {
                                Nome = codigoEstacaoEntrega,
                                CidadeId = cidadeId
                            });
                            estacoesExistentes.Add(codigoEstacaoEntrega);
                            totalImportadas++;
                        }

                        if (totalImportadas > 0)
                        {
                            db.SaveChanges();
                        }

                        File.WriteAllText(flagImportadoEstacoes, $"Importado em {DateTime.UtcNow:O}");
                        app.Logger.LogInformation("Import Dev: estacoes carregadas do lista_correta.txt, total={Total}", totalImportadas);
                    }
                    else
                    {
                        app.Logger.LogInformation("Import Dev: lista_correta.txt ja importado, pulando.");
                    }
                }
                else
                {
                    app.Logger.LogWarning("Import Dev: lista_correta.txt nao encontrado em {Path}", arquivoEstacoes);
                }
            }
            catch (Exception ex)
            {
                app.Logger.LogError(ex, "Import Dev: erro ao importar estacoes do lista_correta.txt");
            }

            // Finaliza o ciclo de importacao unica.
            try
            {
                var baseDir = app.Environment.ContentRootPath;
                var flagImportOnce = Path.Combine(baseDir, ".import.once");
                var flagImportDone = Path.Combine(baseDir, ".import.done");
                File.WriteAllText(flagImportDone, $"Importacao unica concluida em {DateTime.UtcNow:O}");
                if (File.Exists(flagImportOnce))
                {
                    File.Delete(flagImportOnce);
                }
            }
            catch (Exception ex)
            {
                app.Logger.LogError(ex, "Import Dev: erro ao finalizar ciclo de importacao unica");
            }
        }
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllers();

app.Run();

static IEnumerable<string> ReadLinesAuto(string path)
{
    var bytes = File.ReadAllBytes(path);
    try
    {
        var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
        var text = utf8.GetString(bytes);
        return SplitLines(text);
    }
    catch (DecoderFallbackException)
    {
        var encoding = Encoding.GetEncoding(1252); // Windows-1252 (acentos PT-BR)
        var text = encoding.GetString(bytes);
        return SplitLines(text);
    }
}

static IEnumerable<string> SplitLines(string text)
{
    return text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
}

public partial class Program { }

