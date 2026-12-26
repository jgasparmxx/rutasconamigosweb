using Microsoft.AspNetCore.Mvc;
using TkSenderismo.Client.Pages;
using TkSenderismo.Client.Services;
using TkSenderismo.Components;
using TkSenderismo.Shared.Models;
using TkSenderismo.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuración de servicios
builder.Services.AddHttpClient<PostgrestService>();
builder.Services.AddScoped<PostgrestService>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

var app = builder.Build();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// =========================================================================
// REGISTRO DE VISITANTES (IP Y PAÍS VÍA CLOUDFLARE QUICK TUNNEL / NGINX)
// =========================================================================
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? "";
    if (!path.StartsWith("/_framework") && !path.StartsWith("/_content") &&
        !path.StartsWith("/css") && !path.StartsWith("/images") &&
        !path.EndsWith(".js") && !path.EndsWith(".css") && !path.EndsWith(".ico") &&
        !path.EndsWith(".png") && !path.EndsWith(".jpg") && !path.EndsWith(".wasm"))
    {
        var cfIp = context.Request.Headers["CF-Connecting-IP"].FirstOrDefault();
        var cfCountry = context.Request.Headers["CF-IPCountry"].FirstOrDefault() ?? "Local";
        var clientIp = !string.IsNullOrEmpty(cfIp)
            ? cfIp
            : (context.Connection.RemoteIpAddress?.ToString() ?? "Desconocido");

        var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 🌍 VISITANTE | IP: {clientIp} | País: {cfCountry} | {context.Request.Method} {path}";

        var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("VisitorAudit");
        logger.LogInformation("{LogEntry}", logEntry);

        try
        {
            var logsDir = Path.Combine(app.Environment.ContentRootPath, "logs");
            Directory.CreateDirectory(logsDir);
            await File.AppendAllTextAsync(Path.Combine(logsDir, "visitantes.log"), logEntry + Environment.NewLine);
        }
        catch { }
    }

    await next();
});

app.UseAntiforgery();

app.MapStaticAssets();

// =========================================================================
// DESCARGA DIRECTA DE INSTALADORES DE PRUEBA (TEKINS ADMON · 90 DÍAS)
// En producción redirige a GitHub Releases (CDN rápido sin saturar Render).
// =========================================================================
app.MapGet("/downloads/TekinsAdmon-Prueba-Windows-Setup.exe", (IWebHostEnvironment env, IConfiguration config) =>
{
    var filePath = Path.Combine(env.WebRootPath, "downloads", "TekinsAdmon-Prueba-Windows-Setup.exe");
    if (env.IsDevelopment() && File.Exists(filePath))
        return Results.File(filePath, "application/octet-stream", "TekinsAdmon-Prueba-Windows-Setup.exe", enableRangeProcessing: true);

    var releaseUrl = config["Downloads:WindowsAdmonPruebaUrl"]
        ?? "https://github.com/jgasparmxx/rutasconamigosweb/releases/download/admon-prueba-v1/TekinsAdmon-Prueba-Windows-Setup.exe";
    return Results.Redirect(releaseUrl, permanent: false);
});

app.MapGet("/downloads/TekinsAdmon-Prueba-Android-Tablet.apk", (IWebHostEnvironment env, IConfiguration config) =>
{
    var filePath = Path.Combine(env.WebRootPath, "downloads", "TekinsAdmon-Prueba-Android-Tablet.apk");
    if (env.IsDevelopment() && File.Exists(filePath))
        return Results.File(filePath, "application/vnd.android.package-archive", "TekinsAdmon-Prueba-Android-Tablet.apk", enableRangeProcessing: true);

    var releaseUrl = config["Downloads:AndroidTabletAdmonPruebaUrl"]
        ?? "https://github.com/jgasparmxx/rutasconamigosweb/releases/download/admon-prueba-v1/TekinsAdmon-Prueba-Android-Tablet.apk";
    return Results.Redirect(releaseUrl, permanent: false);
});

// =========================================================================
// ENDPOINTS BFF (Backend For Frontend - Cero Secretos en el Cliente)
// =========================================================================

// 1. Autenticación
app.MapPost("/api/auth/login", async ([FromBody] LoginRequest request, PostgrestService service) =>
{
    var response = await service.LoginAsync(request);
    return response.Success ? Results.Ok(response) : Results.BadRequest(response);
});

// 2. Recursos Públicos
app.MapGet("/api/public/agrupaciones", async (PostgrestService service) =>
{
    var data = await service.GetAgrupacionesAsync();
    return Results.Ok(data);
});

app.MapPost("/api/public/agrupaciones/verificar-representante", async ([FromBody] VerificarRepresentanteRequest request, PostgrestService service) =>
{
    var result = await service.VerificarRepresentanteAsync(request.Email, request.Telefono);
    return Results.Ok(result);
});

app.MapPost("/api/public/agrupaciones/registrar", async ([FromBody] RegistroAgrupacionRequest request, PostgrestService service) =>
{
    var result = await service.RegistrarAgrupacionAsync(request);
    return result.Success ? Results.Ok(result) : Results.BadRequest(result);
});

app.MapPost("/api/public/reportes-falta", async ([FromBody] CrearReporteFaltaRequest request, PostgrestService service) =>
{
    var result = await service.RegistrarReporteFaltaAsync(request);
    return result.Success ? Results.Ok(result) : Results.BadRequest(result);
});

app.MapGet("/api/public/rutas", async (PostgrestService service) =>
{
    var data = await service.GetRutasPublicasAsync();
    return Results.Ok(data);
});

app.MapGet("/api/public/invitaciones", async (PostgrestService service) =>
{
    var data = await service.GetInvitacionesPublicasAsync();
    return Results.Ok(data);
});

// 3. Recursos Privados
app.MapGet("/api/private/rutas", async (
    [FromHeader(Name = "Authorization")] string? authHeader,
    [FromQuery] string email,
    [FromQuery] string? idAgrupacion,
    [FromQuery] string? rol,
    PostgrestService service) =>
{
    var token = authHeader?.Replace("Bearer ", "").Trim() ?? string.Empty;
    var data = await service.GetRutasForUserAsync(token, email, idAgrupacion, rol ?? "S");
    return Results.Ok(data);
});

app.MapGet("/api/private/ruta-detalle/{id}", async (string id, PostgrestService service) =>
{
    var data = await service.GetRutaDetalleAsync(id);
    return data != null ? Results.Ok(data) : Results.NotFound();
});

app.MapGet("/api/protected/miembros", async (string? idAgrupacion, PostgrestService service) =>
{
    var data = await service.GetMiembrosAgrupacionAsync(idAgrupacion);
    return Results.Ok(data);
});

app.MapGet("/api/private/invitaciones", async (PostgrestService service) =>
{
    var data = await service.GetInvitacionesAsync();
    return Results.Ok(data);
});

app.MapPost("/api/private/invitaciones", async ([FromBody] InvitacionDto dto, PostgrestService service) =>
{
    var created = await service.CreateInvitacionAsync(dto);
    return created != null ? Results.Ok(created) : Results.BadRequest("No se pudo registrar la salida.");
});

app.MapDelete("/api/private/invitaciones/{id:int}", async (int id, PostgrestService service) =>
{
    var ok = await service.DeleteInvitacionAsync(id);
    return ok ? Results.Ok(new { success = true }) : Results.BadRequest("No se pudo eliminar la salida.");
});

// Gestión de Participación / Mis Fechas de Salida
app.MapGet("/api/private/participantes", async ([FromQuery] string email, PostgrestService service) =>
{
    var data = await service.GetParticipacionesByUserAsync(email);
    return Results.Ok(data);
});

app.MapPost("/api/private/participantes/inscribir", async ([FromBody] ParticipanteInvitacionDto dto, PostgrestService service) =>
{
    var ok = await service.InscribirParticipanteAsync(dto.IdInvitacion, dto.EmailSenderista, dto.TelefonoSenderista);
    return ok ? Results.Ok(new { success = true }) : Results.BadRequest("No se pudo registrar la fecha de salida.");
});

app.MapPost("/api/private/participantes/cancelar", async ([FromBody] ParticipanteInvitacionDto dto, PostgrestService service) =>
{
    var ok = await service.CancelarParticipacionAsync(dto.IdInvitacion, dto.EmailSenderista);
    return ok ? Results.Ok(new { success = true }) : Results.BadRequest("No se pudo cancelar la fecha de salida.");
});

// =========================================================================
// RENDERIZADO BLAZOR HYBRID (SSR + WebAssembly)
// =========================================================================
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(TkSenderismo.Client._Imports).Assembly);

app.Run();
