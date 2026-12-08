using System.Security.Cryptography;
using System.Text;

namespace TkSenderismo.Web.Security;

/// <summary>
/// Módulo Criptográfico en el Servidor (BFF).
/// Implementa AES-256-GCM sin padding con vector de inicialización (IV) de 12 bytes y Tag de 16 bytes.
/// Alojado exclusivamente en el backend (Web) para no exponer claves en el cliente WebAssembly.
/// </summary>
public static class CryptoHelper
{
    private const int IvLengthBytes = 12;
    private const int TagLengthBytes = 16;

    // Clave simétrica AES-256 precompartida (32 bytes) idéntica a Android
    public static readonly byte[] SecretKey = new byte[]
    {
        0x5F, 0x2A, 0x1E, 0x7D, 0x4C, 0x3B, 0x0A, 0x7E,
        0x12, 0x5D, 0x4E, 0x3F, 0x2C, 0x1B, 0x0A, 0x6E,
        0x78, 0x69, 0x5A, 0x4B, 0x3C, 0x2D, 0x1E, 0x0F,
        0x7E, 0x6F, 0x5D, 0x4C, 0x3B, 0x2A, 0x19, 0x08
    };

    /// <summary>
    /// Descifra el contenido de 'datos_encriptados' en formato Base64.
    /// </summary>
    public static string Decrypt(string base64Combined, byte[]? customKey = null)
    {
        if (string.IsNullOrWhiteSpace(base64Combined))
            return string.Empty;

        var combined = Convert.FromBase64String(base64Combined.Trim());
        return Decrypt(combined, customKey);
    }

    /// <summary>
    /// Descifra un arreglo combinado [IV (12 bytes) + Texto Cifrado + Tag (16 bytes)].
    /// </summary>
    public static string Decrypt(byte[] combined, byte[]? customKey = null)
    {
        if (combined == null || combined.Length < IvLengthBytes + TagLengthBytes)
        {
            throw new ArgumentException("Los datos cifrados están incompletos o corruptos.");
        }

        var key = customKey ?? SecretKey;

        // Extraer IV (primeros 12 bytes)
        var iv = new byte[IvLengthBytes];
        Array.Copy(combined, 0, iv, 0, IvLengthBytes);

        // En Java/Android Cipher con AES/GCM/NoPadding, los últimos 16 bytes corresponden al Tag de autenticación
        var ciphertextLength = combined.Length - IvLengthBytes - TagLengthBytes;
        var ciphertext = new byte[ciphertextLength];
        var tag = new byte[TagLengthBytes];

        Array.Copy(combined, IvLengthBytes, ciphertext, 0, ciphertextLength);
        Array.Copy(combined, combined.Length - TagLengthBytes, tag, 0, TagLengthBytes);

        var plaintext = new byte[ciphertextLength];

        using var aesGcm = new AesGcm(key, TagLengthBytes);
        aesGcm.Decrypt(iv, ciphertext, tag, plaintext);

        return Encoding.UTF8.GetString(plaintext);
    }

    /// <summary>
    /// Cifra un texto en claro generando IV aleatorio y concatenando [IV + Ciphertext + Tag].
    /// </summary>
    public static string EncryptToBase64(string plainText, byte[]? customKey = null)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;

        var key = customKey ?? SecretKey;
        var plaintextBytes = Encoding.UTF8.GetBytes(plainText);

        var iv = new byte[IvLengthBytes];
        RandomNumberGenerator.Fill(iv);

        var ciphertext = new byte[plaintextBytes.Length];
        var tag = new byte[TagLengthBytes];

        using var aesGcm = new AesGcm(key, TagLengthBytes);
        aesGcm.Encrypt(iv, plaintextBytes, ciphertext, tag);

        // Combinar [IV + Ciphertext + Tag] para compatibilidad exacta con Java Cipher doFinal
        var combined = new byte[IvLengthBytes + ciphertext.Length + TagLengthBytes];
        Array.Copy(iv, 0, combined, 0, IvLengthBytes);
        Array.Copy(ciphertext, 0, combined, IvLengthBytes, ciphertext.Length);
        Array.Copy(tag, 0, combined, IvLengthBytes + ciphertext.Length, TagLengthBytes);

        return Convert.ToBase64String(combined);
    }
}
