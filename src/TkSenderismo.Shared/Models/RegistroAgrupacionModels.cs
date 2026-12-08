using System.Text.Json.Serialization;

namespace TkSenderismo.Shared.Models;

public class VerificarRepresentanteRequest
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("telefono")]
    public string Telefono { get; set; } = string.Empty;
}

public class VerificarRepresentanteResponse
{
    [JsonPropertyName("existe")]
    public bool Existe { get; set; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;

    [JsonPropertyName("nombre_encontrado")]
    public string? NombreEncontrado { get; set; }

    [JsonPropertyName("email_encontrado")]
    public string? EmailEncontrado { get; set; }

    [JsonPropertyName("agrupacion_actual")]
    public string? AgrupacionActual { get; set; }
}

public class RegistroAgrupacionRequest
{
    [JsonPropertyName("representante_nombre")]
    public string RepresentanteNombre { get; set; } = string.Empty;

    [JsonPropertyName("representante_email")]
    public string RepresentanteEmail { get; set; } = string.Empty;

    [JsonPropertyName("representante_telefono")]
    public string RepresentanteTelefono { get; set; } = string.Empty;

    [JsonPropertyName("nombre_grupo")]
    public string NombreGrupo { get; set; } = string.Empty;

    [JsonPropertyName("frase")]
    public string Frase { get; set; } = string.Empty;

    [JsonPropertyName("logo_base64")]
    public string? LogoBase64 { get; set; }

    [JsonPropertyName("acepta_reglas")]
    public bool AceptaReglas { get; set; }
}

public class RegistroAgrupacionResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;

    [JsonPropertyName("id_agrupacion")]
    public string? IdAgrupacion { get; set; }

    [JsonPropertyName("agrupacion")]
    public AgrupacionDto? Agrupacion { get; set; }

    [JsonPropertyName("senderista_actualizado")]
    public bool SenderistaActualizado { get; set; }
}
