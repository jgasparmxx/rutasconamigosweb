using System.Text.Json.Serialization;

namespace TkSenderismo.Shared.Models;

public class SenderistaDto
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("telefono")]
    public string Telefono { get; set; } = string.Empty;

    [JsonPropertyName("rol")]
    public string Rol { get; set; } = "S";

    [JsonPropertyName("id_agrupacion")]
    public string? IdAgrupacion { get; set; }

    [JsonPropertyName("bloqueado")]
    public bool Bloqueado { get; set; }

    [JsonPropertyName("nivel_senderista")]
    public string? NivelSenderista { get; set; }

    [JsonPropertyName("tipo_sangre")]
    public string? TipoSangre { get; set; }

    [JsonPropertyName("id_beacon")]
    public string? IdBeacon { get; set; }

    [JsonPropertyName("fupdate")]
    public string? Fupdate { get; set; }
}
