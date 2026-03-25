using EstacaoMovelClaro.Models;

namespace EstacaoMovelClaro.ViewModels;

public class CadastroOperacionalViewModel
{
    public Cidade Cidade { get; set; } = new();
    public EstacaoEntrega EstacaoEntrega { get; set; } = new();
    public InstanciaAcesso InstanciaAcesso { get; set; } = new();
    public InterfacePorta InterfacePorta { get; set; } = new();
    public Cliente Cliente { get; set; } = new();
    public EstacaoCliente EstacaoCliente { get; set; } = new();
    public Designacao Designacao { get; set; } = new();
}
