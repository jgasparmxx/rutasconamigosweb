using System.Text.Json.Serialization;

namespace TkSenderismo.Shared.Models;

public class PuntoRutaDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("id_ruta")]
    public string? IdRuta { get; set; }

    [JsonPropertyName("latitud")]
    public double Latitud { get; set; }

    [JsonPropertyName("longitud")]
    public double Longitud { get; set; }

    [JsonPropertyName("altitud")]
    public double Altitud { get; set; }

    [JsonPropertyName("descripcion")]
    public string Descripcion { get; set; } = string.Empty;

    [JsonPropertyName("foto_path")]
    public string? FotoPath { get; set; }

    [JsonPropertyName("es_fin_ruta")]
    public bool EsFinRuta { get; set; }

    [JsonPropertyName("tiene_conectividad")]
    public bool TieneConectividad { get; set; } = true;

    [JsonPropertyName("estado")]
    public int Estado { get; set; } = 1;

    [JsonPropertyName("tiempo")]
    public string? Tiempo { get; set; }

    [JsonPropertyName("fecha_hora")]
    public string? FechaHora { get; set; }

    [JsonPropertyName("orden")]
    public int Orden { get; set; }
}

public class CoordenadaDto
{
    [JsonPropertyName("latitud")]
    public double Latitud { get; set; }

    [JsonPropertyName("longitud")]
    public double Longitud { get; set; }

    [JsonPropertyName("altitud")]
    public double Altitud { get; set; }

    [JsonPropertyName("orden")]
    public int Orden { get; set; }
}

public class RutaDetalleDesencriptadaDto
{
    [JsonPropertyName("ruta")]
    public RutaDto? Ruta { get; set; }

    [JsonPropertyName("puntos")]
    public List<PuntoRutaDto> Puntos { get; set; } = new();

    [JsonPropertyName("traza")]
    public List<CoordenadaDto> Traza { get; set; } = new();
}
