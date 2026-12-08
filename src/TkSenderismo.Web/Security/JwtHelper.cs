using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace TkSenderismo.Web.Security;

/// <summary>
/// Gestor de tokens JWT (HS256) en el Servidor (BFF), compatible con PostgREST y JwtManager.kt de Android.
/// Alojado exclusivamente en el backend (Web) para no exponer secretos de firma en el cliente WebAssembly.
/// </summary>
public static class JwtHelper
{
    public static string GenerateToken(
        string email,
        string telefono = "",
        string rol = "S",
        string? idAgrupacion = null,
        string secretKey = "mi_clave_secreta_super_segura_rutas_sendero_2026",
        int validityDays = 365)
    {
        var cleanEmail = email.Trim().ToLowerInvariant();
        var cleanTelefono = telefono.Trim();
        var cleanRol = string.IsNullOrWhiteSpace(rol) ? "S" : rol.Trim().ToUpperInvariant();

        var nowSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var expSeconds = nowSeconds + (validityDays * 86400L);

        var header = new { alg = "HS256", typ = "JWT" };
        var payload = new Dictionary<string, object>
        {
            { "role", "senderista" },
            { "rol", cleanRol },
            { "email", cleanEmail },
            { "iat", nowSeconds },
            { "exp", expSeconds }
        };

        if (!string.IsNullOrEmpty(cleanTelefono))
        {
            payload["telefono"] = cleanTelefono;
        }

        if (!string.IsNullOrWhiteSpace(idAgrupacion))
        {
            payload["id_agrupacion"] = idAgrupacion.Trim();
        }

        var headerJson = JsonSerializer.Serialize(header);
        var payloadJson = JsonSerializer.Serialize(payload);

        var headerBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
        var payloadBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));
        var signingInput = $"{headerBase64}.{payloadBase64}";

        var secretBytes = Encoding.UTF8.GetBytes(secretKey);
        using var hmac = new HMACSHA256(secretBytes);
        var signatureBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput));
        var signatureBase64 = Base64UrlEncode(signatureBytes);

        return $"{signingInput}.{signatureBase64}";
    }

    public static string Base64UrlEncode(byte[] input)
    {
        var base64 = Convert.ToBase64String(input);
        return base64.Replace("+", "-").Replace("/", "_").TrimEnd('=');
    }

    public static byte[] Base64UrlDecode(string input)
    {
        var base64 = input.Replace("-", "+").Replace("_", "/");
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64);
    }
}
