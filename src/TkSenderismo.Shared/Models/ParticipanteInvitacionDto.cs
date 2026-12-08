using System.Text.Json.Serialization;

namespace TkSenderismo.Shared.Models;

public class ParticipanteInvitacionDto
{
    [JsonPropertyName("id_invitacion")]
    public int IdInvitacion { get; set; }

    [JsonPropertyName("email_senderista")]
    public string EmailSenderista { get; set; } = string.Empty;

    [JsonPropertyName("telefono_senderista")]
    public string? TelefonoSenderista { get; set; }

    [JsonPropertyName("tipo_ruta")]
    public string TipoRuta { get; set; } = "S";

    [JsonPropertyName("cooperacion")]
    public double Cooperacion { get; set; }

    [JsonPropertyName("fecha_registro")]
    public string? FechaRegistro { get; set; }
}
