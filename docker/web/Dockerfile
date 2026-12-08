# Etapa 1: Compilación y publicación
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias
COPY ["src/TkSenderismo.Shared/TkSenderismo.Shared.csproj", "TkSenderismo.Shared/"]
COPY ["src/TkSenderismo.Client/TkSenderismo.Client.csproj", "TkSenderismo.Client/"]
COPY ["src/TkSenderismo.Web/TkSenderismo.Web.csproj", "TkSenderismo.Web/"]

RUN dotnet restore "TkSenderismo.Web/TkSenderismo.Web.csproj"

# Copiar todo el código fuente
COPY src/ .

# Compilar y publicar en modo Release
WORKDIR "/src/TkSenderismo.Web"
RUN dotnet publish "TkSenderismo.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Runtime ligero y seguro
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Puerto interno por defecto en .NET 8/9
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Copiar binarios publicados desde la etapa de compilación
COPY --from=build /app/publish .

# Ejecución con usuario sin privilegios 'app' (seguridad estricta Linux)
USER app

ENTRYPOINT ["dotnet", "TkSenderismo.Web.dll"]
