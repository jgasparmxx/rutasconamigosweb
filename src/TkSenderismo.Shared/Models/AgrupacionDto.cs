using System.Text.Json.Serialization;

namespace TkSenderismo.Shared.Models;

public class AgrupacionDto
{
    [JsonPropertyName("id_agrupacion")]
    public string IdAgrupacion { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("responsable")]
    public string? Responsable { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("telefono")]
    public string? Telefono { get; set; }

    [JsonPropertyName("logo")]
    public string? Logo { get; set; }

    [JsonPropertyName("frase")]
    public string? Frase { get; set; }
}
