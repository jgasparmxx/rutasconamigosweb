# Guía Paso a Paso: Publicar Senderismo con Amigos Gratis con URL Fija en Render

Esta guía te lleva de principio a fin para subir tu portal web **RutaConAmigosWeb** a **Render** (la misma plataforma donde ya tienes tu PostgREST), obteniendo una **URL fija gratuita con HTTPS** (por ejemplo `https://senderismo-con-amigos.onrender.com`) que funciona **24/7 sin tener tu computadora encendida**.

---

## Arquitectura final en la nube

```mermaid
flowchart LR
    Usuario["Celular o PC del Senderista"]
    RenderWeb["Render Web Service (Gratis) - senderismo-con-amigos.onrender.com (Blazor .NET 9 Docker)"]
    RenderAPI["Render PostgREST - postgrest-latest-09dh.onrender.com"]
    DB["Base de Datos PostgreSQL (agrupaciones, rutas, senderistas, reporte_falta)"]
    Docs["GitHub Pages - Términos y Condiciones (/reportar fijo)"]

    Usuario -->|"HTTPS 24/7 URL Fija"| RenderWeb
    Docs -.->|"Enlace directo /reportar"| RenderWeb
    RenderWeb -->|"API REST HTTPS"| RenderAPI
    RenderAPI -->|"SQL"| DB
```

---

## Requisitos previos (ya casi todo listo)
- Tu cuenta de **GitHub** (la misma que usas para `jgasparmxx.github.io`).
- Tu cuenta de **Render** (donde ya corre tu PostgREST).
- Tener instalado **Git** en tu PC Windows.
- Ya dejé preparados en tu proyecto:
  - `render.yaml` (configuración automática para Render).
  - `docker/web/Dockerfile` (compilación en 2 etapas lista para producción).
  - `.gitignore` (protege `.env` y `logs/` para que tus secretos jamás se suban a GitHub).

---

## Paso 1: Crear un repositorio privado en GitHub

1. Entra a **https://github.com** e inicia sesión con tu cuenta (`jgasparmxx`).
2. Haz clic en el botón **`+`** (arriba a la derecha) → **New repository**.
3. Llena solo estos datos:
   - **Repository name:** `RutaConAmigosWeb`
   - **Visibility:** selecciona **Private** *(muy recomendado para mantener tu código privado)*.
   - **NO marques** *"Add a README file"*, *".gitignore"* ni *"License"* (el proyecto ya los tiene).
4. Haz clic en **Create repository**.
5. Copia la URL HTTPS que aparece en pantalla, por ejemplo:
   `https://github.com/jgasparmxx/RutaConAmigosWeb.git`

---

## Paso 2: Subir tu proyecto desde PowerShell a GitHub

Abre **PowerShell** y ejecuta estos comandos uno por uno:

```powershell
cd C:\GASPAR\baches\RutaConAmigosWeb

# 1. Inicializar Git en esta carpeta
git init -b main

# 2. Verificar que .env NO aparezca en la lista (debe estar ignorado)
git status

# 3. Agregar archivos y crear primer commit
git add .
git commit -m "Version inicial portal web Senderismo con Amigos"

# 4. Conectar con tu repositorio de GitHub y subir el codigo
git remote add origin https://github.com/jgasparmxx/RutaConAmigosWeb.git
git push -u origin main
```

> **Nota:** Si Git te pide iniciar sesión, se abrirá una ventana del navegador para autorizar tu cuenta de GitHub.

---

## Paso 3: Crear el Web Service gratuito en Render

1. Entra a **https://dashboard.render.com** e inicia sesión.
2. Haz clic en **+ New** (arriba a la derecha) → selecciona **Web Service** *(o **Blueprint** si prefieres que lea `render.yaml` automáticamente)*.
3. Conecta tu repositorio **`jgasparmxx/RutaConAmigosWeb`**.
   - Si no aparece en la lista, haz clic en **Configure GitHub App** y dale permiso a ese repositorio.
4. Configura el servicio así:
   - **Name:** `senderismo-con-amigos` *(este nombre definirá tu URL fija: `https://senderismo-con-amigos.onrender.com` — si ya estuviera ocupado, prueba `rutas-con-amigos` o `tksenderismo-web`)*.
   - **Region:** elige la misma región donde tienes tu PostgREST (ej. `Oregon (US West)` o `Ohio (US East)`).
   - **Branch:** `main`
   - **Language / Runtime:** **Docker**
   - **Dockerfile Path:** `./docker/web/Dockerfile`
   - **Docker Build Context Directory:** `.`
   - **Instance Type:** **Free** (`$0 / month`)

---

## Paso 4: Agregar las Variables de Entorno en Render

En la misma pantalla de creación (sección **Environment Variables**), agrega exactamente estas **7 variables** (toma los valores reales de tu archivo `.env` local):

| Key (Nombre exacto) | Value (Valor) |
| :--- | :--- |
| `PORT` | `8080` |
| `ASPNETCORE_HTTP_PORTS` | `8080` |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ApiSettings__BaseUrl` | `https://postgrest-latest-09dh.onrender.com` |
| `ApiSettings__JwtSecret` | *(copia el valor de `JWT_SECRET` de tu `.env`)* |
| `CloudinarySettings__CloudName` | *(copia el valor de `CLOUDINARY_CLOUD_NAME` de tu `.env`)* |
| `CloudinarySettings__ApiKey` | *(copia el valor de `CLOUDINARY_API_KEY` de tu `.env`)* |

> **Importante:** Fíjate que llevan **doble guion bajo `__`** (`ApiSettings__BaseUrl`, `ApiSettings__JwtSecret`, etc.), tal como está configurado en ASP.NET Core y en tu `docker-compose.yml`.

---

## Paso 5: Desplegar y verificar tu URL fija

1. Haz clic en **Deploy Web Service**.
2. Render empezará a compilar tu `Dockerfile` en la nube (la primera vez tarda **entre 3 y 5 minutos**).
3. Cuando los logs muestren **`Your service is live 🎉`**, arriba a la izquierda verás tu URL fija permanente, por ejemplo:
   - **Portal principal:** `https://senderismo-con-amigos.onrender.com`
   - **Reporte de faltas directo:** `https://senderismo-con-amigos.onrender.com/reportar`
4. Abre ambas direcciones en tu celular (con datos móviles) y prueba:
   - La **Demo Interactiva** (`Ver Ruta: La Campana`)
   - El modal **¡Agrega tu agrupación!**
   - El formulario **Reportar una falta** (`/reportar`)
   - El **Inicio de Sesión** en el Portal.

---

## Paso 6: Actualizar tus Condiciones de Uso y Google Play / App Store

Ahora que la URL ya **no cambia nunca**, puedes pegarla con total seguridad en:
1. Tu sitio de **Términos y Condiciones** (`https://jgasparmxx.github.io/tkssenderismo-docs/`), Sección 6:
   - Enlace principal de reportes: `https://senderismo-con-amigos.onrender.com/reportar`
   - Respaldo legal: `tksenderismo.soporte@gmail.com`
2. **Google Play Console** y **App Store Connect** (URL de soporte / moderación de contenido UGC).

---

## Paso 7: ¿Cómo actualizar la web cuando hagamos cambios en el futuro?

Ya no necesitas reconstruir Docker en tu PC para publicar en Internet. Cada vez que modifiquemos el código aquí, solo ejecutas en PowerShell:

```powershell
cd C:\GASPAR\baches\RutaConAmigosWeb
git add .
git commit -m "Descripcion corta del cambio"
git push
```

Render detectará el `git push` automáticamente, compilará la nueva versión y actualizará tu sitio web sin que tengas que tocar el panel.

---

## Qué debes saber del Plan Gratis de Render (Transparencia)

- **Costo:** `$0` (gratis, sin costo mensual).
- **HTTPS y WebSockets (Blazor):** Incluidos automáticamente.
- **Logs de visitantes:** En Render entra a tu servicio → pestaña **Logs** y verás en vivo las entradas `🌍 VISITANTE | IP: ...`.
- **Modo reposo (Cold Start):** En el plan gratuito, si nadie entra durante **15 minutos**, Render pone el servidor a dormir. La siguiente persona que abra la página esperará unos **30 a 50 segundos** mientras despierta (exactamente igual que tu PostgREST actual); después de eso navegará súper rápido.
- **Cuándo dar el siguiente paso:** Cuando tengas mucho tráfico diario y quieras respuesta instantánea 24/7 (0 segundos de espera) o dominio propio (ej. `https://rutaconamigos.com`), en el mismo Render puedes conectar tu dominio propio (gratis el DNS) o subir el plan a **Starter ($7 USD/mes)** con un clic.
