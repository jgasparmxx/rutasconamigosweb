using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.JSInterop;
using TkSenderismo.Shared.Models;

namespace TkSenderismo.Client.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    private const string TokenStorageKey = "tksenderismo_token";
    private const string UserStorageKey = "tksenderismo_user";
    private const string AgrupacionStorageKey = "tksenderismo_agrupacion";

    public string? Token { get; private set; }
    public SenderistaDto? CurrentSenderista { get; private set; }
    public AgrupacionDto? CurrentAgrupacion { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(Token) && CurrentSenderista != null;

    // Variables dinámicas para el Shell / Header (Personalización por Agrupación - White Label)
    public string HeaderLogo => !string.IsNullOrEmpty(CurrentAgrupacion?.Logo) 
        ? CurrentAgrupacion.Logo 
        : "/images/ruta_con_amigos_header.jpg";

    public string HeaderTitle => !string.IsNullOrEmpty(CurrentAgrupacion?.Nombre) 
        ? CurrentAgrupacion.Nombre 
        : "Senderismo con amigos";

    public string HeaderSubtitle => IsAuthenticated 
        ? (CurrentSenderista?.Rol switch 
            { 
                "O" => "Organizador • " + (CurrentAgrupacion?.Nombre ?? "Club"), 
                "A" => "Administrador • " + (CurrentAgrupacion?.Nombre ?? "Club"), 
                "G" => "Guía de Ruta", 
                _ => "Senderista Miembro" 
            }) 
        : "Senderismo Compartido";

    public event Action? OnAuthStateChanged;

    public AuthService(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    public async Task InitializeAsync()
    {
        try
        {
            var storedToken = await _js.InvokeAsync<string?>("sessionStorage.getItem", TokenStorageKey);
            var storedUserJson = await _js.InvokeAsync<string?>("sessionStorage.getItem", UserStorageKey);
            var storedAgrupacionJson = await _js.InvokeAsync<string?>("sessionStorage.getItem", AgrupacionStorageKey);

            if (!string.IsNullOrEmpty(storedToken) && !string.IsNullOrEmpty(storedUserJson))
            {
                Token = storedToken;
                CurrentSenderista = JsonSerializer.Deserialize<SenderistaDto>(storedUserJson);

                if (!string.IsNullOrEmpty(storedAgrupacionJson))
                {
                    CurrentAgrupacion = JsonSerializer.Deserialize<AgrupacionDto>(storedAgrupacionJson);
                }

                await SetProtectionActive(true);
                OnAuthStateChanged?.Invoke();
            }
        }
        catch
        {
            // Entornos de prerenderizado donde JSInterop no está activo aún
        }
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/api/auth/login", request);
            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

            if (result != null && result.Success && !string.IsNullOrEmpty(result.Token))
            {
                Token = result.Token;
                CurrentSenderista = result.Senderista;
                CurrentAgrupacion = result.Agrupacion;

                await _js.InvokeVoidAsync("sessionStorage.setItem", TokenStorageKey, Token);
                await _js.InvokeVoidAsync("sessionStorage.setItem", UserStorageKey, JsonSerializer.Serialize(CurrentSenderista));

                if (CurrentAgrupacion != null)
                {
                    await _js.InvokeVoidAsync("sessionStorage.setItem", AgrupacionStorageKey, JsonSerializer.Serialize(CurrentAgrupacion));
                }

                await SetProtectionActive(true);
                OnAuthStateChanged?.Invoke();
                return result;
            }

            return result ?? new LoginResponse { Success = false, ErrorMessage = "Error inesperado en autenticación." };
        }
        catch (Exception ex)
        {
            return new LoginResponse
            {
                Success = false,
                ErrorMessage = $"Fallo al conectar con el servidor: {ex.Message}"
            };
        }
    }

    public async Task LogoutAsync()
    {
        Token = null;
        CurrentSenderista = null;
        CurrentAgrupacion = null;

        try
        {
            await _js.InvokeVoidAsync("sessionStorage.removeItem", TokenStorageKey);
            await _js.InvokeVoidAsync("sessionStorage.removeItem", UserStorageKey);
            await _js.InvokeVoidAsync("sessionStorage.removeItem", AgrupacionStorageKey);
            await SetProtectionActive(false);
        }
        catch { }

        OnAuthStateChanged?.Invoke();
    }

    public bool CanExport()
    {
        if (CurrentSenderista == null) return false;
        var r = CurrentSenderista.Rol?.Trim().ToUpperInvariant() ?? "S";
        return r is "O" or "A" or "G";
    }

    private async Task SetProtectionActive(bool active)
    {
        try
        {
            await _js.InvokeVoidAsync("SenderismoProtection.setPrivatePortalActive", active);
        }
        catch { }
    }
}
