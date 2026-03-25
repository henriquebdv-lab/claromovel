using Microsoft.AspNetCore.Http;

namespace EstacaoMovelClaro.DTOs;

/// <summary>
/// DTO para upload de arquivo da importação.
/// </summary>
public class ImportacaoUploadDto
{
    public IFormFile Arquivo { get; set; } = default!;
}
