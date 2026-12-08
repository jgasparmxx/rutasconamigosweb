@echo off
setlocal EnableExtensions EnableDelayedExpansion
chcp 65001 >nul
title Senderismo con Amigos - Publicar URL Publica

cd /d "%~dp0"

echo ========================================================================
echo   SENDERISMO CON AMIGOS - PUBLICADOR DE URL TEMPORAL (CLOUDFLARE)
echo ========================================================================
echo.

:: 1. Verificar si Docker Desktop esta encendido
docker info >nul 2>&1
if errorlevel 1 (
    echo [1/4] Docker Desktop no esta corriendo. Intentando iniciarlo...
    if exist "%LOCALAPPDATA%\Programs\DockerDesktop\Docker Desktop.exe" (
        start "" "%LOCALAPPDATA%\Programs\DockerDesktop\Docker Desktop.exe"
    ) else if exist "%ProgramFiles%\Docker\Docker\Docker Desktop.exe" (
        start "" "%ProgramFiles%\Docker\Docker\Docker Desktop.exe"
    ) else (
        echo [ERROR] No se encontro Docker Desktop. Abrelo manualmente y vuelve a ejecutar este archivo.
        goto :END_PAUSE
    )

    echo       Esperando a que el motor de Docker este listo...
    set /a WAIT_COUNT=0
    :WAIT_DOCKER
    timeout /t 2 /nobreak >nul
    docker info >nul 2>&1
    if not errorlevel 1 goto :DOCKER_OK
    set /a WAIT_COUNT+=1
    if !WAIT_COUNT! GEQ 45 (
        echo [ERROR] Docker tardo demasiado en iniciar. Espera a que aparezca en verde y ejecuta de nuevo.
        goto :END_PAUSE
    )
    goto :WAIT_DOCKER
)

:DOCKER_OK
echo [1/4] Docker Desktop activo.

:: 2. Levantar los contenedores (web, proxy y tunnel)
echo [2/4] Levantando contenedores (web, proxy y tunnel)...
docker compose up -d
if errorlevel 1 (
    echo [ERROR] Fallo al levantar los contenedores con docker compose.
    goto :END_PAUSE
)

:: 3. Esperar y extraer la ultima URL activa del tunel de Cloudflare
echo [3/4] Obteniendo enlace publico de Cloudflare...
set "PUBLIC_URL="
for /L %%i in (1,1,15) do (
    for /f "usebackq delims=" %%u in (`powershell -NoProfile -Command "$m = (docker logs senderismo_tunnel 2>&1 | Select-String -Pattern 'https://[a-z0-9-]+\.trycloudflare\.com' -AllMatches | Select-Object -Last 1); if ($m) { $m.Matches[-1].Value }"`) do (
        set "PUBLIC_URL=%%u"
    )
    if defined PUBLIC_URL goto :URL_FOUND
    timeout /t 2 /nobreak >nul
)

echo [ERROR] No se pudo obtener la URL de trycloudflare.com. Revisa: docker logs senderismo_tunnel
goto :END_PAUSE

:URL_FOUND
:: 4. Copiar al portapapeles y guardar archivo de referencia
echo !PUBLIC_URL!| clip
echo !PUBLIC_URL!> "%~dp0url_publica_actual.txt"

echo [4/4] Publicacion lista!
echo.
echo ========================================================================
echo   URL PUBLICA (copiada al portapapeles - Ctrl+V para pegar):
echo.
echo     !PUBLIC_URL!
echo.
echo   URL directa de reportes:
echo     !PUBLIC_URL!/reportar
echo.
echo   URL local en esta PC:
echo     http://localhost:8088
echo ========================================================================
echo.
echo   Tambien se guardo en: url_publica_actual.txt
echo   (Si quieres generar una URL nueva distinta, ejecuta: docker compose restart tunnel)
echo.

:END_PAUSE
if /i not "%~1"=="--nopause" pause
endlocal
