using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using TkSenderismo.Shared.Models;
using TkSenderismo.Web.Security;

namespace TkSenderismo.Web.Services;

public class PostgrestService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    private readonly ILogger<PostgrestService> _logger;

    public PostgrestService(HttpClient httpClient, IConfiguration config, ILogger<PostgrestService> logger)
    {
        _httpClient = httpClient;
        _config = config;
        _logger = logger;

        var baseUrl = _config["ApiSettings:BaseUrl"] 
                      ?? _config["API_BASE_URL"] 
                      ?? "https://postgrest-latest-09dh.onrender.com";

        _httpClient.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    private string GetJwtSecret()
    {
        return _config["ApiSettings:JwtSecret"] 
               ?? _config["JWT_SECRET"] 
               ?? "mi_clave_secreta_super_segura_rutas_sendero_2026";
    }

    public async Task<List<AgrupacionDto>> GetAgrupacionesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("agrupaciones?select=id_agrupacion,nombre,responsable,email,telefono,logo,frase&order=nombre.asc");
            if (!response.IsSuccessStatusCode)
                return new List<AgrupacionDto>();

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<AgrupacionDto>>(json) ?? new List<AgrupacionDto>();
            foreach (var a in list)
            {
                if (!string.IsNullOrEmpty(a.Logo))
                {
                    a.Logo = FormatLogoToDataUri(a.Logo);
                }
            }
            return list;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener agrupaciones");
            return new List<AgrupacionDto>();
        }
    }

    public async Task<List<RutaDto>> GetRutasPublicasAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("rutas?publico=eq.true&order=fecha.desc.nullslast&limit=20");
            if (!response.IsSuccessStatusCode)
                return new List<RutaDto>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<RutaDto>>(json) ?? new List<RutaDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener rutas públicas");
            return new List<RutaDto>();
        }
    }

    public async Task<List<InvitacionDto>> GetInvitacionesPublicasAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("invitaciones_ruta?es_publico=eq.true&order=fecha_hora_salida.desc&limit=100");
            if (!response.IsSuccessStatusCode)
                return new List<InvitacionDto>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<InvitacionDto>>(json) ?? new List<InvitacionDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener invitaciones públicas");
            return new List<InvitacionDto>();
        }
    }

    public async Task<List<InvitacionDto>> GetInvitacionesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("invitaciones_ruta?order=fecha_hora_salida.desc&limit=300");
            if (!response.IsSuccessStatusCode)
                return new List<InvitacionDto>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<InvitacionDto>>(json) ?? new List<InvitacionDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener invitaciones");
            return new List<InvitacionDto>();
        }
    }

    public async Task<InvitacionDto?> CreateInvitacionAsync(InvitacionDto dto)
    {
        try
        {
            var nowIso = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss");
            var payload = new Dictionary<string, object?>
            {
                ["id_ruta"] = dto.IdRuta,
                ["telefono"] = dto.Telefono ?? "",
                ["fecha_hora_salida"] = dto.FechaHoraSalida,
                ["punto_reunion"] = dto.PuntoReunion ?? "",
                ["link_google_maps"] = string.IsNullOrWhiteSpace(dto.LinkGoogleMaps) ? null : dto.LinkGoogleMaps,
                ["cooperacion_minima"] = dto.CooperacionMinima,
                ["fecha_limite_registro"] = string.IsNullOrWhiteSpace(dto.FechaLimiteRegistro) ? null : dto.FechaLimiteRegistro,
                ["fecha_creacion"] = nowIso,
                ["nivel"] = string.IsNullOrWhiteSpace(dto.Nivel) ? "INTERMEDIO" : dto.Nivel,
                ["instrucciones"] = dto.Instrucciones ?? "",
                ["nombre_agrupacion"] = dto.NombreAgrupacion ?? "",
                ["costo"] = dto.Costo,
                ["comentario"] = string.IsNullOrWhiteSpace(dto.Comentario) ? null : dto.Comentario,
                ["tipo_ruta"] = "S",
                ["es_publico"] = dto.EsPublico,
                ["fupdate"] = nowIso
            };

            using var req = new HttpRequestMessage(HttpMethod.Post, "invitaciones_ruta")
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json")
            };
            req.Headers.Add("Prefer", "return=representation");

            var response = await _httpClient.SendAsync(req);
            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Error al crear invitación en PostgREST: {Err}", err);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<InvitacionDto>>(json);
            return list?.FirstOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear invitación");
            return null;
        }
    }

    public async Task<bool> DeleteInvitacionAsync(int idInvitacion)
    {
        try
        {
            // Eliminar participantes asociados primero
            await _httpClient.DeleteAsync($"participantes_invitacion?id_invitacion=eq.{idInvitacion}");
            var response = await _httpClient.DeleteAsync($"invitaciones_ruta?id_invitacion=eq.{idInvitacion}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar invitación {Id}", idInvitacion);
            return false;
        }
    }

    public async Task<List<ParticipanteInvitacionDto>> GetParticipacionesByUserAsync(string email)
    {
        try
        {
            var cleanEmail = Uri.EscapeDataString(email.Trim().ToLowerInvariant());
            var response = await _httpClient.GetAsync($"participantes_invitacion?email_senderista=eq.{cleanEmail}&select=id_invitacion,email_senderista,telefono_senderista,cooperacion,fecha_registro,tipo_ruta");
            if (!response.IsSuccessStatusCode)
                return new List<ParticipanteInvitacionDto>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ParticipanteInvitacionDto>>(json) ?? new List<ParticipanteInvitacionDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar participaciones del senderista {Email}", email);
            return new List<ParticipanteInvitacionDto>();
        }
    }

    public async Task<bool> InscribirParticipanteAsync(int idInvitacion, string email, string? telefono)
    {
        try
        {
            var dto = new Dictionary<string, object>
            {
                ["id_invitacion"] = idInvitacion,
                ["email_senderista"] = email.Trim().ToLowerInvariant(),
                ["telefono_senderista"] = telefono ?? "",
                ["tipo_ruta"] = "S",
                ["cooperacion"] = 0.0,
                ["fecha_registro"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss")
            };

            using var req = new HttpRequestMessage(HttpMethod.Post, "participantes_invitacion")
            {
                Content = new StringContent(JsonSerializer.Serialize(dto), System.Text.Encoding.UTF8, "application/json")
            };
            req.Headers.Add("Prefer", "resolution=merge-duplicates,return=representation");

            var response = await _httpClient.SendAsync(req);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar participante en salida {Id}", idInvitacion);
            return false;
        }
    }

    public async Task<bool> CancelarParticipacionAsync(int idInvitacion, string email)
    {
        try
        {
            var cleanEmail = Uri.EscapeDataString(email.Trim().ToLowerInvariant());
            var response = await _httpClient.DeleteAsync($"participantes_invitacion?id_invitacion=eq.{idInvitacion}&email_senderista=eq.{cleanEmail}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar participación en salida {Id}", idInvitacion);
            return false;
        }
    }

    public async Task<SenderistaDto?> GetSenderistaByEmailAsync(string email)
    {
        try
        {
            var encodedEmail = Uri.EscapeDataString(email.Trim().ToLowerInvariant());
            var response = await _httpClient.GetAsync($"senderistas?email=eq.{encodedEmail}&limit=1");
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<SenderistaDto>>(json);
            return list?.FirstOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar senderista por email");
            return null;
        }
    }

    public async Task<List<RutaDto>> GetRutasForUserAsync(string token, string email, string? idAgrupacion, string rol)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, "rutas?order=fecha.desc.nullslast");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(req);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<RutaDto>>(json) ?? new List<RutaDto>();
            }

            // Fallback de consulta si RLS aún no está activo en PostgREST
            var fallbackQuery = "rutas?publico=eq.true&order=fecha.desc.nullslast";
            var fallbackResp = await _httpClient.GetAsync(fallbackQuery);
            if (fallbackResp.IsSuccessStatusCode)
            {
                var json = await fallbackResp.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<RutaDto>>(json) ?? new List<RutaDto>();
            }

            return new List<RutaDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar rutas para el usuario");
            return new List<RutaDto>();
        }
    }

    public async Task<RutaDetalleDesencriptadaDto?> GetRutaDetalleAsync(string idRuta)
    {
        try
        {
            var encodedId = Uri.EscapeDataString(idRuta.Trim());
            var response = await _httpClient.GetAsync($"rutas?id=eq.{encodedId}&limit=1");
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<RutaDto>>(json);
            var ruta = list?.FirstOrDefault();
            if (ruta == null) return null;

            var result = new RutaDetalleDesencriptadaDto
            {
                Ruta = ruta
            };

            // Si contiene datos_encriptados, descifrarlos con AES-256-GCM
            if (!string.IsNullOrWhiteSpace(ruta.DatosEncriptados))
            {
                try
                {
                    var decryptedJson = CryptoHelper.Decrypt(ruta.DatosEncriptados);
                    using var doc = JsonDocument.Parse(decryptedJson);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("puntos", out var puntosEl))
                    {
                        result.Puntos = JsonSerializer.Deserialize<List<PuntoRutaDto>>(puntosEl.GetRawText()) ?? new();
                    }

                    if (root.TryGetProperty("traza", out var trazaEl))
                    {
                        result.Traza = JsonSerializer.Deserialize<List<CoordenadaDto>>(trazaEl.GetRawText()) ?? new();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "No se pudieron descifrar los datos de la ruta {Id}", idRuta);
                }
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener detalle de ruta");
            return null;
        }
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var cleanEmail = request.Email.Trim().ToLowerInvariant();
        var cleanPassword = request.Password.Trim();

        var senderista = await GetSenderistaByEmailAsync(cleanEmail);
        if (senderista == null)
        {
            return new LoginResponse
            {
                Success = false,
                ErrorMessage = "El correo electrónico no se encuentra registrado como senderista."
            };
        }

        if (senderista.Bloqueado)
        {
            return new LoginResponse
            {
                Success = false,
                ErrorMessage = "Tu cuenta se encuentra suspendida temporalmente. Contacta a tu administrador."
            };
        }

        // Validación de contraseña: los últimos 4 dígitos del teléfono registrado (igual que la app nativa)
        var rawDigits = new string(senderista.Telefono.Where(char.IsDigit).ToArray());
        var last4 = rawDigits.Length >= 4 ? rawDigits[^4..] : rawDigits;
        var directLast4 = senderista.Telefono.Length >= 4 ? senderista.Telefono[^4..] : senderista.Telefono;

        if (cleanPassword != last4 && cleanPassword != directLast4)
        {
            return new LoginResponse
            {
                Success = false,
                ErrorMessage = "Contraseña o credenciales incorrectas."
            };
        }

        // Generar JWT HS256 firmado con el secreto
        var secret = GetJwtSecret();
        var token = JwtHelper.GenerateToken(
            email: senderista.Email,
            telefono: senderista.Telefono,
            rol: senderista.Rol,
            idAgrupacion: senderista.IdAgrupacion,
            secretKey: secret,
            validityDays: 30
        );

        // Obtener datos y logo de la agrupación para el cascarón personalizado (White-label)
        var agrupacion = await GetAgrupacionByIdAsync(senderista.IdAgrupacion);

        return new LoginResponse
        {
            Success = true,
            Token = token,
            Senderista = senderista,
            Agrupacion = agrupacion
        };
    }

    public async Task<AgrupacionDto?> GetAgrupacionByIdAsync(string? idAgrupacion)
    {
        if (string.IsNullOrWhiteSpace(idAgrupacion)) return null;

        try
        {
            var encodedId = Uri.EscapeDataString(idAgrupacion.Trim());
            var response = await _httpClient.GetAsync($"agrupaciones?id_agrupacion=eq.{encodedId}&limit=1");
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<AgrupacionDto>>(json);
            var agrupacion = list?.FirstOrDefault();
            if (agrupacion != null && !string.IsNullOrEmpty(agrupacion.Logo))
            {
                agrupacion.Logo = FormatLogoToDataUri(agrupacion.Logo);
            }
            return agrupacion;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener agrupacion {Id}", idAgrupacion);
            return null;
        }
    }

    public async Task<List<SenderistaDto>> GetMiembrosAgrupacionAsync(string? idAgrupacion)
    {
        if (string.IsNullOrWhiteSpace(idAgrupacion)) return new();
        try
        {
            var encodedId = Uri.EscapeDataString(idAgrupacion.Trim());
            var response = await _httpClient.GetAsync($"senderistas?id_agrupacion=eq.{encodedId}&select=nombre,rol,nivel_senderista&order=nombre.asc");
            if (!response.IsSuccessStatusCode)
                return new();

            var json = await response.Content.ReadAsStringAsync();
            var miembros = JsonSerializer.Deserialize<List<SenderistaDto>>(json) ?? new();
            return miembros
                .Where(m =>
                {
                    var rol = m.Rol?.Trim().ToUpperInvariant();
                    return rol is "S" or "G";
                })
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener miembros de agrupacion {Id}", idAgrupacion);
            return new();
        }
    }

    public static string FormatLogoToDataUri(string rawLogo)
    {
        if (string.IsNullOrWhiteSpace(rawLogo))
            return "/images/ruta_con_amigos_header.jpg";

        if (rawLogo.StartsWith("http://") || rawLogo.StartsWith("https://") || rawLogo.StartsWith("/") || rawLogo.StartsWith("data:image"))
            return rawLogo;

        // Si viene como bytea hex de Postgres: \x89504e...
        if (rawLogo.StartsWith("\\x") || rawLogo.StartsWith("0x"))
        {
            try
            {
                var hex = rawLogo.Substring(2);
                var bytes = Convert.FromHexString(hex);
                var base64 = Convert.ToBase64String(bytes);
                return $"data:image/png;base64,{base64}";
            }
            catch
            {
                return "/images/ruta_con_amigos_header.jpg";
            }
        }

        return $"data:image/png;base64,{rawLogo}";
    }

    // =========================================================================
    // REGISTRO DE NUEVAS AGRUPACIONES Y VALIDACIÓN DE REPRESENTANTE
    // =========================================================================

    private async Task<SenderistaDto?> FindSenderistaByEmailCaseInsensitiveAsync(string email)
    {
        var clean = email.Trim();
        var lower = clean.ToLowerInvariant();

        // 1. Búsqueda exacta en minúsculas (caso más común)
        var exact = await GetSenderistaByEmailAsync(lower);
        if (exact != null) return exact;

        // 2. Respaldo insensible a mayúsculas (ilike) validando coincidencia exacta en C#
        try
        {
            var encoded = Uri.EscapeDataString(clean);
            var response = await _httpClient.GetAsync($"senderistas?email=ilike.{encoded}&limit=5");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<SenderistaDto>>(json);
            return list?.FirstOrDefault(s =>
                string.Equals(s.Email?.Trim(), clean, StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en búsqueda case-insensitive de senderista {Email}", email);
            return null;
        }
    }

    private static bool TelefonoCoincide(string? almacenado, string? ingresado)
    {
        if (string.IsNullOrWhiteSpace(almacenado) || string.IsNullOrWhiteSpace(ingresado))
            return false;

        var trimA = almacenado.Trim();
        var trimB = ingresado.Trim();
        if (string.Equals(trimA, trimB, StringComparison.OrdinalIgnoreCase))
            return true;

        var digitsA = new string(trimA.Where(char.IsDigit).ToArray());
        var digitsB = new string(trimB.Where(char.IsDigit).ToArray());

        if (digitsA.Length < 7 || digitsB.Length < 7)
            return false;

        if (digitsA == digitsB)
            return true;

        // Permitir coincidencia cuando uno incluye código de país (ej. +52) y el otro son los 10 dígitos locales
        if (digitsA.Length >= 10 && digitsB.Length >= 10)
        {
            return digitsA[^10..] == digitsB[^10..];
        }

        return false;
    }

    private async Task<(SenderistaDto? Senderista, VerificarRepresentanteResponse Result)> VerificarRepresentanteInternalAsync(string email, string telefono)
    {
        var cleanEmail = (email ?? string.Empty).Trim();
        var cleanTel = (telefono ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(cleanEmail) || !cleanEmail.Contains('@'))
        {
            return (null, new VerificarRepresentanteResponse
            {
                Existe = false,
                Mensaje = "Ingresa un correo electrónico válido del representante."
            });
        }

        if (string.IsNullOrWhiteSpace(cleanTel) || cleanTel.Count(char.IsDigit) < 7)
        {
            return (null, new VerificarRepresentanteResponse
            {
                Existe = false,
                Mensaje = "Ingresa un número de teléfono válido del representante (mínimo 7 dígitos)."
            });
        }

        var senderista = await FindSenderistaByEmailCaseInsensitiveAsync(cleanEmail);
        if (senderista == null)
        {
            return (null, new VerificarRepresentanteResponse
            {
                Existe = false,
                Mensaje = "El correo electrónico no está registrado como senderista en el sistema. El representante debe registrarse primero desde la app móvil."
            });
        }

        if (senderista.Bloqueado)
        {
            return (null, new VerificarRepresentanteResponse
            {
                Existe = false,
                Mensaje = "La cuenta del representante se encuentra suspendida. Contacta al administrador."
            });
        }

        if (!TelefonoCoincide(senderista.Telefono, cleanTel))
        {
            return (null, new VerificarRepresentanteResponse
            {
                Existe = false,
                Mensaje = "El teléfono no coincide con el número registrado para este correo en el sistema."
            });
        }

        return (senderista, new VerificarRepresentanteResponse
        {
            Existe = true,
            NombreEncontrado = senderista.Nombre,
            EmailEncontrado = senderista.Email,
            AgrupacionActual = senderista.IdAgrupacion,
            Mensaje = $"Representante verificado en el sistema ({senderista.Nombre}). Al crear el grupo se le asignará automáticamente esta nueva agrupación."
        });
    }

    public async Task<VerificarRepresentanteResponse> VerificarRepresentanteAsync(string email, string telefono)
    {
        var (_, result) = await VerificarRepresentanteInternalAsync(email, telefono);
        return result;
    }

    private static string GenerarCodigoAgrupacionBase(string nombreGrupo)
    {
        var normalized = nombreGrupo.Trim().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in normalized)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (cat != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }

        var ascii = sb.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
        ascii = Regex.Replace(ascii, @"[^A-Z0-9]+", "_").Trim('_');

        if (string.IsNullOrWhiteSpace(ascii))
            ascii = "GRP";

        return ascii.Length > 32 ? ascii[..32].TrimEnd('_') : ascii;
    }

    public async Task<RegistroAgrupacionResponse> RegistrarAgrupacionAsync(RegistroAgrupacionRequest request)
    {
        try
        {
            if (!request.AceptaReglas)
            {
                return new RegistroAgrupacionResponse
                {
                    Success = false,
                    Mensaje = "Debes aceptar las reglas de la comunidad y los Términos y Condiciones para continuar."
                };
            }

            var repNombre = (request.RepresentanteNombre ?? string.Empty).Trim();
            var repEmail = (request.RepresentanteEmail ?? string.Empty).Trim();
            var repTel = (request.RepresentanteTelefono ?? string.Empty).Trim();
            var nombreGrupo = (request.NombreGrupo ?? string.Empty).Trim();
            var frase = (request.Frase ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(repNombre) || string.IsNullOrWhiteSpace(repEmail) || string.IsNullOrWhiteSpace(repTel))
            {
                return new RegistroAgrupacionResponse
                {
                    Success = false,
                    Mensaje = "Completa todos los datos del representante (nombre, correo y teléfono)."
                };
            }

            if (string.IsNullOrWhiteSpace(nombreGrupo))
            {
                return new RegistroAgrupacionResponse
                {
                    Success = false,
                    Mensaje = "Ingresa el nombre de la agrupación."
                };
            }

            if (string.IsNullOrWhiteSpace(frase))
            {
                return new RegistroAgrupacionResponse
                {
                    Success = false,
                    Mensaje = "Ingresa la frase o lema identificativo del grupo."
                };
            }

            if (nombreGrupo.Length > 150) nombreGrupo = nombreGrupo[..150];
            if (repNombre.Length > 150) repNombre = repNombre[..150];
            if (repEmail.Length > 150) repEmail = repEmail[..150];
            if (repTel.Length > 30) repTel = repTel[..30];
            if (frase.Length > 200) frase = frase[..200];

            // 1. Verificar previamente que el representante esté registrado en senderistas (email y teléfono)
            var (senderista, verificacion) = await VerificarRepresentanteInternalAsync(repEmail, repTel);
            if (!verificacion.Existe || senderista == null)
            {
                return new RegistroAgrupacionResponse
                {
                    Success = false,
                    Mensaje = verificacion.Mensaje
                };
            }

            // 2. Consultar agrupaciones existentes para evitar duplicados y generar id_agrupacion único
            var existingIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var existingResp = await _httpClient.GetAsync("agrupaciones?select=id_agrupacion,nombre");
            if (existingResp.IsSuccessStatusCode)
            {
                var existingJson = await existingResp.Content.ReadAsStringAsync();
                var existentes = JsonSerializer.Deserialize<List<AgrupacionDto>>(existingJson) ?? new();

                if (existentes.Any(a => string.Equals(a.Nombre?.Trim(), nombreGrupo, StringComparison.OrdinalIgnoreCase)))
                {
                    return new RegistroAgrupacionResponse
                    {
                        Success = false,
                        Mensaje = $"Ya existe una agrupación registrada con el nombre \"{nombreGrupo}\"."
                    };
                }

                foreach (var item in existentes)
                {
                    if (!string.IsNullOrWhiteSpace(item.IdAgrupacion))
                        existingIds.Add(item.IdAgrupacion.Trim());
                }
            }

            var baseId = GenerarCodigoAgrupacionBase(nombreGrupo);
            var nuevoId = baseId;
            int suffix = 2;
            while (existingIds.Contains(nuevoId))
            {
                var candidate = $"{baseId}_{suffix}";
                nuevoId = candidate.Length > 50 ? candidate[..50] : candidate;
                suffix++;
            }

            // 3. Procesar logo a formato bytea hex de PostgreSQL (\x...)
            string? logoByteaHex = null;
            if (!string.IsNullOrWhiteSpace(request.LogoBase64))
            {
                var rawBase64 = request.LogoBase64.Trim();
                var commaIdx = rawBase64.IndexOf(',');
                if (commaIdx >= 0)
                    rawBase64 = rawBase64[(commaIdx + 1)..];

                try
                {
                    var logoBytes = Convert.FromBase64String(rawBase64);
                    if (logoBytes.Length > 2 * 1024 * 1024)
                    {
                        return new RegistroAgrupacionResponse
                        {
                            Success = false,
                            Mensaje = "El logo supera el tamaño máximo permitido (2 MB). Por favor sube una imagen más ligera."
                        };
                    }

                    logoByteaHex = "\\x" + Convert.ToHexString(logoBytes).ToLowerInvariant();
                }
                catch
                {
                    return new RegistroAgrupacionResponse
                    {
                        Success = false,
                        Mensaje = "El archivo de logo no tiene un formato de imagen válido."
                    };
                }
            }

            // 4. Insertar la nueva agrupación en PostgreSQL vía PostgREST
            var nowUtc = DateTime.UtcNow;
            var payload = new Dictionary<string, object?>
            {
                ["id_agrupacion"] = nuevoId,
                ["nombre"] = nombreGrupo,
                ["responsable"] = repNombre,
                ["telefono"] = repTel,
                ["email"] = senderista.Email.Trim().ToLowerInvariant(),
                ["frase"] = frase,
                ["logo"] = logoByteaHex,
                ["fecha_creacion"] = nowUtc.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                ["fupdate"] = nowUtc.ToString("yyyy-MM-ddTHH:mm:ss")
            };

            using var createReq = new HttpRequestMessage(HttpMethod.Post, "agrupaciones")
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
            createReq.Headers.Add("Prefer", "return=representation");

            var createResp = await _httpClient.SendAsync(createReq);
            if (!createResp.IsSuccessStatusCode)
            {
                var errBody = await createResp.Content.ReadAsStringAsync();
                _logger.LogWarning("Error al insertar agrupación en PostgREST: {Status} {Body}", createResp.StatusCode, errBody);
                return new RegistroAgrupacionResponse
                {
                    Success = false,
                    Mensaje = "No se pudo registrar la agrupación en la base de datos. Intenta nuevamente en unos momentos."
                };
            }

            var createdJson = await createResp.Content.ReadAsStringAsync();
            var createdList = JsonSerializer.Deserialize<List<AgrupacionDto>>(createdJson);
            var createdAgrupacion = createdList?.FirstOrDefault();
            if (createdAgrupacion != null && !string.IsNullOrEmpty(createdAgrupacion.Logo))
            {
                createdAgrupacion.Logo = FormatLogoToDataUri(createdAgrupacion.Logo);
            }

            // 5. Actualizar la agrupación del senderista representante en la tabla senderistas
            var encodedSenderistaEmail = Uri.EscapeDataString(senderista.Email.Trim());
            var patchPayload = new Dictionary<string, object?>
            {
                ["id_agrupacion"] = nuevoId,
                ["fupdate"] = nowUtc.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            using var patchReq = new HttpRequestMessage(HttpMethod.Patch, $"senderistas?email=eq.{encodedSenderistaEmail}")
            {
                Content = new StringContent(JsonSerializer.Serialize(patchPayload), Encoding.UTF8, "application/json")
            };
            patchReq.Headers.Add("Prefer", "return=representation");

            var patchResp = await _httpClient.SendAsync(patchReq);
            var senderistaActualizado = patchResp.IsSuccessStatusCode;

            if (!senderistaActualizado)
            {
                var patchErr = await patchResp.Content.ReadAsStringAsync();
                _logger.LogWarning("Agrupación {Id} creada, pero falló actualizar senderista {Email}: {Err}", nuevoId, senderista.Email, patchErr);
            }

            return new RegistroAgrupacionResponse
            {
                Success = true,
                IdAgrupacion = nuevoId,
                Agrupacion = createdAgrupacion,
                SenderistaActualizado = senderistaActualizado,
                Mensaje = senderistaActualizado
                    ? $"¡Agrupación \"{nombreGrupo}\" registrada con éxito! Se actualizó automáticamente la agrupación del representante ({senderista.Email})."
                    : $"Agrupación \"{nombreGrupo}\" registrada con código {nuevoId}, pero no se pudo actualizar automáticamente el perfil del representante."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al registrar agrupación");
            return new RegistroAgrupacionResponse
            {
                Success = false,
                Mensaje = "Ocurrió un error inesperado al procesar el registro. Inténtalo de nuevo."
            };
        }
    }

    // =========================================================================
    // REPORTE DE FALTAS Y MODERACIÓN UGC (reporte_falta)
    // =========================================================================

    private static string GenerarFolioReporte(DateTime utcNow)
    {
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var bytes = System.Security.Cryptography.RandomNumberGenerator.GetBytes(5);
        var suffix = new char[5];
        for (int i = 0; i < 5; i++)
        {
            suffix[i] = alphabet[bytes[i] % alphabet.Length];
        }
        return $"REP-{utcNow:yyyyMMdd}-{new string(suffix)}";
    }

    public async Task<CrearReporteFaltaResponse> RegistrarReporteFaltaAsync(CrearReporteFaltaRequest request)
    {
        try
        {
            var nombre = (request.ReportanteNombre ?? string.Empty).Trim();
            var email = (request.ReportanteEmail ?? string.Empty).Trim().ToLowerInvariant();
            var telefono = (request.ReportanteTelefono ?? string.Empty).Trim();
            var rutaRef = (request.RutaReferencia ?? string.Empty).Trim();
            var puntoRef = string.IsNullOrWhiteSpace(request.PuntoReferencia) ? null : request.PuntoReferencia.Trim();
            var tipoFalta = (request.TipoFalta ?? string.Empty).Trim().ToUpperInvariant();
            var accion = (request.AccionSolicitada ?? string.Empty).Trim().ToUpperInvariant();
            var descripcion = (request.DescripcionFalta ?? string.Empty).Trim();
            var agrupacionRef = string.IsNullOrWhiteSpace(request.AgrupacionReferencia) ? null : request.AgrupacionReferencia.Trim();
            var idAgrupRef = string.IsNullOrWhiteSpace(request.IdAgrupacionReferencia) ? null : request.IdAgrupacionReferencia.Trim();

            // Validación estricta (incluyendo teléfono obligatorio por código)
            if (string.IsNullOrWhiteSpace(nombre) || nombre.Length < 3)
                return new CrearReporteFaltaResponse { Success = false, Mensaje = "Ingresa tu nombre completo para registrar el reporte." };

            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || !email.Contains('.'))
                return new CrearReporteFaltaResponse { Success = false, Mensaje = "Ingresa un correo electrónico válido para notificarte la resolución." };

            var digitosTel = new string(telefono.Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(telefono) || digitosTel.Length < 10)
                return new CrearReporteFaltaResponse { Success = false, Mensaje = "El teléfono es obligatorio (ingresa al menos 10 dígitos válidos)." };

            if (!DateOnly.TryParse(request.FechaDescubrimiento, out var fechaDesc))
                return new CrearReporteFaltaResponse { Success = false, Mensaje = "Selecciona una fecha válida en la que detectaste la falta." };

            if (fechaDesc > DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)))
                return new CrearReporteFaltaResponse { Success = false, Mensaje = "La fecha en que descubriste la falta no puede ser futura." };

            if (string.IsNullOrWhiteSpace(rutaRef) || rutaRef.Length < 3)
                return new CrearReporteFaltaResponse { Success = false, Mensaje = "Indica el nombre de la ruta o una referencia clara para ubicarla." };

            if (!ReporteFaltaCatalogo.TiposFalta.Any(t => t.Codigo == tipoFalta))
                return new CrearReporteFaltaResponse { Success = false, Mensaje = "Selecciona el tipo de falta que deseas reportar." };

            if (!ReporteFaltaCatalogo.AccionesSolicitadas.Any(a => a.Codigo == accion))
                return new CrearReporteFaltaResponse { Success = false, Mensaje = "Selecciona la acción que solicitas realizar." };

            if (string.IsNullOrWhiteSpace(descripcion) || descripcion.Length < 10)
                return new CrearReporteFaltaResponse { Success = false, Mensaje = "Describe con un poco más de detalle lo que estás reportando (mínimo 10 caracteres)." };

            // Recortes seguros a longitudes de columna PostgreSQL
            if (nombre.Length > 150) nombre = nombre[..150];
            if (email.Length > 150) email = email[..150];
            if (telefono.Length > 30) telefono = telefono[..30];
            if (rutaRef.Length > 200) rutaRef = rutaRef[..200];
            if (puntoRef != null && puntoRef.Length > 200) puntoRef = puntoRef[..200];
            if (agrupacionRef != null && agrupacionRef.Length > 150) agrupacionRef = agrupacionRef[..150];
            if (idAgrupRef != null && idAgrupRef.Length > 50) idAgrupRef = idAgrupRef[..50];
            if (descripcion.Length > 2000) descripcion = descripcion[..2000];

            // Evidencia opcional a bytea hex (\x...)
            string? evidenciaHex = null;
            if (!string.IsNullOrWhiteSpace(request.EvidenciaBase64))
            {
                var raw = request.EvidenciaBase64.Trim();
                var commaIdx = raw.IndexOf(',');
                if (commaIdx >= 0) raw = raw[(commaIdx + 1)..];

                try
                {
                    var bytes = Convert.FromBase64String(raw);
                    if (bytes.Length > 2 * 1024 * 1024)
                        return new CrearReporteFaltaResponse { Success = false, Mensaje = "La imagen de evidencia supera el límite de 2 MB." };

                    evidenciaHex = "\\x" + Convert.ToHexString(bytes).ToLowerInvariant();
                }
                catch
                {
                    return new CrearReporteFaltaResponse { Success = false, Mensaje = "La imagen de evidencia no tiene un formato válido." };
                }
            }

            var nowUtc = DateTime.UtcNow;
            var folio = GenerarFolioReporte(nowUtc);
            var prioridad = ReporteFaltaCatalogo.ObtenerPrioridad(tipoFalta);
            var origen = string.IsNullOrWhiteSpace(request.Origen) ? "WEB" : request.Origen.Trim().ToUpperInvariant();
            if (origen.Length > 20) origen = origen[..20];

            var payload = new Dictionary<string, object?>
            {
                ["folio"] = folio,
                ["reportante_nombre"] = nombre,
                ["reportante_email"] = email,
                ["reportante_telefono"] = telefono,
                ["es_propietario_terreno"] = request.EsPropietarioTerreno,
                ["origen"] = origen,
                ["fecha_descubrimiento"] = fechaDesc.ToString("yyyy-MM-dd"),
                ["id_agrupacion_referencia"] = idAgrupRef,
                ["agrupacion_referencia"] = agrupacionRef ?? "No especificada / Ruta pública",
                ["ruta_referencia"] = rutaRef,
                ["punto_referencia"] = puntoRef,
                ["tipo_falta"] = tipoFalta,
                ["descripcion_falta"] = descripcion,
                ["accion_solicitada"] = accion,
                ["evidencia_imagen"] = evidenciaHex,
                ["estado"] = "R",
                ["prioridad"] = prioridad,
                ["notificado_email"] = false,
                ["fecha_registro"] = nowUtc.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                ["fupdate"] = nowUtc.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            using var req = new HttpRequestMessage(HttpMethod.Post, "reporte_falta")
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
            req.Headers.Add("Prefer", "return=representation");

            var resp = await _httpClient.SendAsync(req);
            if (!resp.IsSuccessStatusCode)
            {
                var err = await resp.Content.ReadAsStringAsync();
                _logger.LogWarning("Error al insertar reporte_falta en PostgREST: {Status} {Err}", resp.StatusCode, err);
                return new CrearReporteFaltaResponse
                {
                    Success = false,
                    Mensaje = "No se pudo guardar el reporte en el servidor en este momento. Intenta de nuevo en unos segundos."
                };
            }

            return new CrearReporteFaltaResponse
            {
                Success = true,
                Folio = folio,
                Prioridad = prioridad,
                FechaRegistro = nowUtc.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                Mensaje = "Tu reporte fue registrado correctamente. Guarda tu folio; revisaremos el caso en menos de 24 horas y te enviaremos la resolución por correo electrónico."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al registrar reporte_falta");
            return new CrearReporteFaltaResponse
            {
                Success = false,
                Mensaje = "Ocurrió un error inesperado al registrar tu reporte. Por favor intenta nuevamente."
            };
        }
    }
}
