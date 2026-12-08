using System.Text.Json.Serialization;

namespace TkSenderismo.Shared.Models;

public class RutaDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("descripcion")]
    public string? Descripcion { get; set; }

    [JsonPropertyName("distancia_gps")]
    public double DistanciaGps { get; set; }

    [JsonPropertyName("distancia_beacons")]
    public double DistanciaBeacons { get; set; }

    [JsonPropertyName("distancia_km")]
    public double DistanciaKm
    {
        get
        {
            if (_distanciaKm > 0) return _distanciaKm;
            if (DistanciaGps > 0)
                return DistanciaGps > 100 ? DistanciaGps / 1000.0 : DistanciaGps;
            if (DistanciaBeacons > 0)
                return DistanciaBeacons > 100 ? DistanciaBeacons / 1000.0 : DistanciaBeacons;
            return 0;
        }
        set => _distanciaKm = value;
    }
    private double _distanciaKm;

    [JsonPropertyName("desnivel_positivo")]
    public double DesnivelPositivo { get; set; }

    [JsonPropertyName("desnivel_negativo")]
    public double? DesnivelNegativo { get; set; }

    [JsonPropertyName("dificultad")]
    public string Dificultad
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_dificultad))
                return _dificultad;

            // Algoritmo de cálculo de dificultad de rutas_admon (Entities.kt / RoutesScreen.kt)
            var distanceKm = DistanciaKm;
            var desnivel = DesnivelPositivo;
            if (distanceKm >= 15.0 || desnivel >= 800.0) return "EXPERTO";
            if (distanceKm < 8.0 && desnivel < 300.0) return "PRINCIPIANTE";
            return "INTERMEDIO";
        }
        set => _dificultad = value;
    }
    private string _dificultad = string.Empty;

    [JsonPropertyName("duracion_segundos")]
    public long DuracionSegundos { get; set; }

    [JsonPropertyName("conectividad")]
    public double Conectividad { get; set; }

    [JsonPropertyName("telefono_creador")]
    public string? TelefonoCreador { get; set; }

    [JsonPropertyName("fecha")]
    public string? Fecha { get; set; }

    [JsonPropertyName("publico")]
    public bool Publico { get; set; }

    [JsonPropertyName("email_creador")]
    public string? EmailCreador { get; set; }

    [JsonPropertyName("agrupacion")]
    public string? Agrupacion { get; set; }

    [JsonPropertyName("datos_encriptados")]
    public string? DatosEncriptados { get; set; }

    [JsonPropertyName("fupdate")]
    public string? Fupdate { get; set; }
}
