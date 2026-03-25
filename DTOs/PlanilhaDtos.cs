namespace EstacaoMovelClaro.DTOs;

public class PlanilhaEstacaoEntregaDto
{
    public long EstacaoEntregaId { get; set; }
    public string EstacaoEntregaNome { get; set; } = string.Empty;
    public decimal BandaTotal { get; set; }
    public decimal? BandaInstancia1 { get; set; }
    public long CidadeId { get; set; }
    public string CidadeNome { get; set; } = string.Empty;
    public List<PlanilhaLinhaDto> Linhas { get; set; } = new();
    public PlanilhaLookupsDto Lookups { get; set; } = new();
}

public class PlanilhaLinhaDto
{
    public long? DesignacaoId { get; set; }
    public long InterfacePortaId { get; set; }
    public long InstanciaAcessoId { get; set; }
    public int NumeroInstancia { get; set; }
    public string Porta { get; set; } = string.Empty;
    public string Posicao { get; set; } = string.Empty;
    public string? PosZte { get; set; }
    public string Ip { get; set; } = string.Empty;
    public long? ClienteId { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public long? EstacaoClienteId { get; set; }
    public string EstacaoClienteCodigo { get; set; } = string.Empty;
    public DateOnly? Data { get; set; }
    public decimal? Vel { get; set; }
    public string? Oswf { get; set; }
    public string? Cir { get; set; }
    public string? DesignacaoTexto { get; set; }
}

public class PlanilhaLookupsDto
{
    public List<ClienteLookupDto> Clientes { get; set; } = new();
    public List<PlanilhaEstacaoClienteLookupDto> EstacoesCliente { get; set; } = new();
    public List<PlanilhaInstanciaAcessoLookupDto> InstanciasAcesso { get; set; } = new();
    public List<PlanilhaInterfacePortaLookupDto> InterfacesPorta { get; set; } = new();
}

public class PlanilhaInstanciaAcessoLookupDto
{
    public long Id { get; set; }
    public int NumeroInstancia { get; set; }
}

public class PlanilhaInterfacePortaLookupDto
{
    public long Id { get; set; }
    public long InstanciaAcessoId { get; set; }
    public string Porta { get; set; } = string.Empty;
    public string Posicao { get; set; } = string.Empty;
    public string? PosZte { get; set; }
    public string Ip { get; set; } = string.Empty;
}

public class PlanilhaEstacaoClienteLookupDto
{
    public long Id { get; set; }
    public long ClienteId { get; set; }
    public string Codigo { get; set; } = string.Empty;
}

public class PlanilhaLinhaCreateDto
{
    public long EstacaoEntregaId { get; set; }
    public DateOnly? Data { get; set; }
    public decimal? Vel { get; set; }
    public string? Oswf { get; set; }
    public string? Cir { get; set; }
    public string? DesignacaoTexto { get; set; }

    public long? ClienteId { get; set; }
    public string? ClienteNome { get; set; }

    public long? EstacaoClienteId { get; set; }
    public string? EstacaoClienteCodigo { get; set; }

    public long? InterfacePortaId { get; set; }
    public long? InstanciaAcessoId { get; set; }
    public int? NumeroInstancia { get; set; }

    public string? Porta { get; set; }
    public string? Posicao { get; set; }
    public string? PosZte { get; set; }
    public string? Ip { get; set; }
}

public class PlanilhaBandaUpdateDto
{
    public decimal Banda { get; set; }
}

public class PlanilhaBaseCreateDto
{
    public long EstacaoEntregaId { get; set; }
    public string Porta { get; set; } = string.Empty;
    public string? Posicao { get; set; }
    public string? PosZte { get; set; }
    public string Ip { get; set; } = string.Empty;
}
