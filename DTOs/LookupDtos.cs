namespace EstacaoMovelClaro.DTOs;

/// <summary>
/// DTOs simples para relacionamentos (evita ciclos e excesso de dados).
/// </summary>
public class CidadeLookupDto
{
    public long Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
}

public class EstacaoEntregaLookupDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
}

public class InstanciaAcessoLookupDto
{
    public long Id { get; set; }
    public int NumeroInstancia { get; set; }
    public string Caminho { get; set; } = string.Empty;
}

public class InterfacePortaLookupDto
{
    public long Id { get; set; }
    public string Porta { get; set; } = string.Empty;
    public string Posicao { get; set; } = string.Empty;
}

public class ClienteLookupDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
}

public class EstacaoClienteLookupDto
{
    public long Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
}
