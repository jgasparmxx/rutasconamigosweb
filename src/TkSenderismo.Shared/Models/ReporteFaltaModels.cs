using System.Text.Json.Serialization;

namespace TkSenderismo.Shared.Models;

public sealed record TipoFaltaOpcion(string Codigo, string Icono, string Titulo, string Descripcion, string Prioridad);
public sealed record AccionSolicitadaOpcion(string Codigo, string Icono, string Titulo);

public static class ReporteFaltaCatalogo
{
    public static readonly IReadOnlyList<TipoFaltaOpcion> TiposFalta = new[]
    {
        new TipoFaltaOpcion(
            "FOTOS_PERSONAS",
            "📸",
            "Presencia de personas o selfies",
            "Fotografías de personas, retratos o fotos recreativas (solo se permiten fotos del terreno e hitos).",
            "NORMAL"
        ),
        new TipoFaltaOpcion(
            "PROPIEDAD_PRIVADA",
            "🚧",
            "Invasión de propiedad privada o sitio sagrado",
            "Mapeo o fotos de predios privados sin autorización, o sitios ceremoniales/arqueológicos protegidos.",
            "ALTA"
        ),
        new TipoFaltaOpcion(
            "FAUNA_PROTEGIDA",
            "🦅",
            "Exposición de fauna silvestre protegida",
            "Divulgación de coordenadas de nidos protegidos o guaridas de animales de riesgo.",
            "ALTA"
        ),
        new TipoFaltaOpcion(
            "FILTROS_ENGANO",
            "⚠️",
            "Filtros o información peligrosa del terreno",
            "Filtros que alteren la topografía real o indicaciones engañosas que pongan en riesgo al senderista.",
            "ALTA"
        ),
        new TipoFaltaOpcion(
            "CONTENIDO_OFENSIVO",
            "🚫",
            "Violencia, odio, contenido sexual o spam",
            "Material ofensivo, acoso, violencia, contenido inapropiado o publicidad no autorizada.",
            "CRITICA"
        ),
        new TipoFaltaOpcion(
            "CSAM_MENOR",
            "🚨",
            "Abuso infantil (CSAM/CSAE) o menor de 18 años",
            "Tolerancia cero: atención crítica inmediata y reporte a autoridades competentes.",
            "CRITICA"
        ),
        new TipoFaltaOpcion(
            "OTRO",
            "📋",
            "Otra falta a las reglas de la comunidad",
            "Cualquier otro incumplimiento a los Términos de Uso y convivencia en montaña.",
            "NORMAL"
        )
    };

    public static readonly IReadOnlyList<AccionSolicitadaOpcion> AccionesSolicitadas = new[]
    {
        new AccionSolicitadaOpcion("ELIMINAR_IMAGEN", "🖼️", "Eliminar la imagen del punto"),
        new AccionSolicitadaOpcion("ELIMINAR_PUNTO", "📍", "Eliminar el punto de la ruta"),
        new AccionSolicitadaOpcion("ELIMINAR_RUTA", "🗺️", "Eliminar la ruta completa"),
        new AccionSolicitadaOpcion("SANCIONAR_SENDERISTA", "👤", "Evaluar sanción / baja al senderista"),
        new AccionSolicitadaOpcion("MULTIPLE", "⚖️", "Eliminar contenido y sancionar al senderista")
    };

    public static string ObtenerPrioridad(string? tipoFalta)
    {
        var match = TiposFalta.FirstOrDefault(t => string.Equals(t.Codigo, tipoFalta, StringComparison.OrdinalIgnoreCase));
        return match?.Prioridad ?? "NORMAL";
    }

    public static string ObtenerNombreTipoFalta(string? codigo)
    {
        var match = TiposFalta.FirstOrDefault(t => string.Equals(t.Codigo, codigo, StringComparison.OrdinalIgnoreCase));
        return match != null ? $"{match.Icono} {match.Titulo}" : (codigo ?? "Falta reportada");
    }

    public static string ObtenerNombreAccion(string? codigo)
    {
        var match = AccionesSolicitadas.FirstOrDefault(a => string.Equals(a.Codigo, codigo, StringComparison.OrdinalIgnoreCase));
        return match != null ? $"{match.Icono} {match.Titulo}" : (codigo ?? "Por definir");
    }
}

public class CrearReporteFaltaRequest
{
    [JsonPropertyName("reportante_nombre")]
    public string ReportanteNombre { get; set; } = string.Empty;

    [JsonPropertyName("reportante_email")]
    public string ReportanteEmail { get; set; } = string.Empty;

    [JsonPropertyName("reportante_telefono")]
    public string ReportanteTelefono { get; set; } = string.Empty;

    [JsonPropertyName("es_propietario_terreno")]
    public bool EsPropietarioTerreno { get; set; }

    [JsonPropertyName("origen")]
    public string Origen { get; set; } = "WEB";

    [JsonPropertyName("fecha_descubrimiento")]
    public string FechaDescubrimiento { get; set; } = string.Empty;

    [JsonPropertyName("id_agrupacion_referencia")]
    public string? IdAgrupacionReferencia { get; set; }

    [JsonPropertyName("agrupacion_referencia")]
    public string? AgrupacionReferencia { get; set; }

    [JsonPropertyName("ruta_referencia")]
    public string RutaReferencia { get; set; } = string.Empty;

    [JsonPropertyName("punto_referencia")]
    public string? PuntoReferencia { get; set; }

    [JsonPropertyName("tipo_falta")]
    public string TipoFalta { get; set; } = string.Empty;

    [JsonPropertyName("descripcion_falta")]
    public string DescripcionFalta { get; set; } = string.Empty;

    [JsonPropertyName("accion_solicitada")]
    public string AccionSolicitada { get; set; } = string.Empty;

    [JsonPropertyName("evidencia_base64")]
    public string? EvidenciaBase64 { get; set; }
}

public class CrearReporteFaltaResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;

    [JsonPropertyName("folio")]
    public string? Folio { get; set; }

    [JsonPropertyName("prioridad")]
    public string? Prioridad { get; set; }

    [JsonPropertyName("fecha_registro")]
    public string? FechaRegistro { get; set; }
}
