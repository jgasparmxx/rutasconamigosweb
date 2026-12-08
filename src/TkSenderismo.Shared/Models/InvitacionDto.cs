using System.Text.Json.Serialization;

namespace TkSenderismo.Shared.Models;

public class InvitacionDto
{
    [JsonPropertyName("id_invitacion")]
    public int IdInvitacion { get; set; }

    [JsonPropertyName("id_ruta")]
    public string IdRuta { get; set; } = string.Empty;

    [JsonPropertyName("telefono")]
    public string? Telefono { get; set; }

    [JsonPropertyName("fecha_hora_salida")]
    public string? FechaHoraSalida { get; set; }

    [JsonPropertyName("punto_reunion")]
    public string? PuntoReunion { get; set; }

    [JsonPropertyName("link_google_maps")]
    public string? LinkGoogleMaps { get; set; }

    [JsonPropertyName("cooperacion_minima")]
    public double CooperacionMinima { get; set; }

    [JsonPropertyName("fecha_limite_registro")]
    public string? FechaLimiteRegistro { get; set; }

    [JsonPropertyName("fecha_creacion")]
    public string? FechaCreacion { get; set; }

    [JsonPropertyName("nivel")]
    public string? Nivel { get; set; }

    [JsonPropertyName("instrucciones")]
    public string? Instrucciones { get; set; }

    [JsonPropertyName("latitud")]
    public double? Latitud { get; set; }

    [JsonPropertyName("longitud")]
    public double? Longitud { get; set; }

    [JsonPropertyName("nombre_agrupacion")]
    public string? NombreAgrupacion { get; set; }

    [JsonPropertyName("costo")]
    public double Costo { get; set; }

    [JsonPropertyName("comentario")]
    public string? Comentario { get; set; }

    [JsonPropertyName("desglose_costos")]
    public string? DesgloseCostos { get; set; }

    [JsonPropertyName("tipo_ruta")]
    public string TipoRuta { get; set; } = "S";

    [JsonPropertyName("es_publico")]
    public bool EsPublico { get; set; } = true;

    [JsonPropertyName("fupdate")]
    public string? Fupdate { get; set; }

    // Propiedades calculadas / enriquecidas en cliente
    [JsonIgnore]
    public string? NombreRuta { get; set; }

    [JsonIgnore]
    public DateTime? FechaSalidaParsed
    {
        get
        {
            if (string.IsNullOrWhiteSpace(FechaHoraSalida)) return null;
            if (DateTime.TryParse(FechaHoraSalida, out var d)) return d;
            return null;
        }
    }

    [JsonIgnore]
    public bool EsFinalizada => FechaSalidaParsed.HasValue && FechaSalidaParsed.Value < DateTime.Now;
}
