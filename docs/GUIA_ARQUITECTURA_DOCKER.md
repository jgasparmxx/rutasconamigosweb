# Guía de Arquitectura: Docker, Nginx y la "Magia" de las URLs en RutaConAmigosWeb

Documento técnico-didáctico sobre cómo está armada la infraestructura web de **Senderismo con Amigos** y cómo funciona la publicación automática a Internet mediante Docker Compose, Nginx y Cloudflare Tunnel.

---

## 1. ¿Qué es Docker en palabras simples?

Piensa en un **contenedor Docker** como una **mini-computadora Linux empaquetada** que solo trae lo estrictamente necesario para ejecutar un programa específico.

- **Imagen (`Image`):** Es el *molde o receta* congelada (por ejemplo: Nginx o tu app .NET compilada).
- **Contenedor (`Container`):** Es el *programa ya encendido* a partir de ese molde.
- **Docker Compose (`docker-compose.yml`):** Es el *director de orquesta*. Con un solo comando (`docker compose up -d`) crea una **red privada virtual** y enciende los 3 contenedores ya cableados entre sí.
- **Volumen (`Volume`):** Es una *carpeta compartida* entre tu Windows y el contenedor para que archivos importantes (como `./logs`) se conserven en tu disco duro aunque apagues Docker.

---

## 2. ¿Cómo está armado lo que tenemos?

Tu aplicación corre en **3 contenedores especializados** aislados dentro de una red interna privada llamada `senderismo_net`:

```mermaid
flowchart TD
    Celular["Usuario en Celular o PC externa (Internet)"]
    LocalPC["Tu propia PC (Navegador en localhost:8088)"]
    CF["Nube de Cloudflare (URL publica HTTPS trycloudflare.com)"]

    subgraph DockerHost["Tu PC Windows - Docker Desktop (Red privada: senderismo_net)"]
        Tunnel["Contenedor 3: senderismo_tunnel (cloudflared - Tunel cifrado de salida)"]
        Proxy["Contenedor 2: senderismo_proxy (Nginx - Puerto interno 80 / Windows 8088)"]
        Web["Contenedor 1: senderismo_web (Blazor .NET 9 - Puerto interno 8080)"]
    end

    Logs["Carpeta Windows: ./logs (visitantes.log y nginx)"]
    API["PostgREST en Render (API REST sobre PostgreSQL)"]
    DB["Base de Datos PostgreSQL (agrupaciones, senderistas, rutas)"]

    Celular -->|"1. Abre HTTPS trycloudflare.com"| CF
    CF -->|"2. Envia peticion por el tunel cifrado"| Tunnel
    Tunnel -->|"3. Reenvia a http://proxy:80"| Proxy
    LocalPC -->|"Acceso local http://localhost:8088"| Proxy
    Proxy -->|"4. Pasa trafico HTTP y WebSockets a http://web:8080"| Web
    Proxy -.->|"Guarda access.log y error.log"| Logs
    Web -.->|"Guarda visitantes.log (IP y Pais)"| Logs
    Web -->|"5. Consulta y guarda datos (HTTPS)"| API
    API -->|"6. SQL sobre tablas"| DB
```

### Rol de cada contenedor

| Contenedor | Rol (Analogía) | Qué hace exactamente | Puerto |
| :--- | :--- | :--- | :--- |
| **`senderismo_web`** | **El Cerebro** (Blazor .NET 9) | Renderiza las pantallas, procesa logins, consulta PostgREST, registra agrupaciones y guarda `visitantes.log`. Se construye con `docker/web/Dockerfile`. | `8080` *(solo red interna, invisible desde fuera)* |
| **`senderismo_proxy`** | **El Portero / Recepcionista** (Nginx) | Recibe todo el tráfico, comprime respuestas (`gzip`), mantiene los WebSockets de Blazor (SignalR), añade cabeceras de seguridad y reenvía a `senderismo_web`. Configurado en `docker/nginx/nginx.conf`. | Interno `80` → Windows `8088` |
| **`senderismo_tunnel`** | **El Puente Seguro a Internet** (Cloudflared) | Abre una conexión cifrada **hacia afuera** rumbo a Cloudflare y canaliza el tráfico público hacia `http://proxy:80`. | Ninguno entrante *(solo saliente)* |

### ¿Por qué el `Dockerfile` tiene 2 etapas?
1. **Etapa 1 (`build` con SDK .NET 9):** Restaura dependencias y compila tu código C#/Blazor en modo `Release`.
2. **Etapa 2 (`final` con ASP.NET Runtime 9):** Copia únicamente los binarios ya compilados, descarta el SDK y ejecuta la app con el usuario restringido `app` (sin privilegios de administrador). Es más ligero, rápido y seguro.

---

## 3. ¿Cómo funciona la "magia" de las URLs?

### ¿Por qué normalmente nadie puede entrar a tu PC?
1. Tu computadora está detrás de un **router doméstico (NAT + firewall)** con IP privada (`192.168.x.x`).
2. Tu proveedor de Internet bloquea puertos entrantes y cambia tu IP pública.
3. No tienes certificado SSL (HTTPS) instalado en tu PC.

### El truco de Cloudflare Quick Tunnel (de adentro hacia afuera)
En lugar de abrir puertas en tu router para que Internet entre, **`senderismo_tunnel` abre una conexión cifrada hacia afuera** contra los servidores de Cloudflare:

```mermaid
sequenceDiagram
    participant PC as senderismo_tunnel (Tu PC)
    participant CF as Servidores de Cloudflare
    participant Cel as Celular de un Senderista
    participant Ngx as senderismo_proxy (Nginx)
    participant Web as senderismo_web (Blazor)

    PC->>CF: 1. Abre tunel cifrado QUIC de salida (sin abrir puertos en router)
    CF-->>PC: 2. Asigna URL temporal + HTTPS gratis (ej. xxx.trycloudflare.com)
    Cel->>CF: 3. El usuario abre https://xxx.trycloudflare.com
    CF->>PC: 4. Cloudflare empuja la peticion por el tunel ya abierto
    PC->>Ngx: 5. Entrega en http://proxy:80 (con IP y Pais en cabeceras CF)
    Ngx->>Web: 6. Reenvia a http://web:8080
    Web-->>Ngx: 7. Responde HTML, CSS y datos de rutas
    Ngx-->>PC: 8. Comprime con gzip y devuelve
    PC-->>CF: 9. Viaja cifrado de regreso por el tunel
    CF-->>Cel: 10. El celular recibe la pagina con candado HTTPS
```

### Puntos clave
- **`http://localhost:8088` vs `https://....trycloudflare.com`:**
  - `localhost:8088` va directo a `senderismo_proxy` en tu PC (solo funciona en tu máquina).
  - `https://....trycloudflare.com` viaja por Cloudflare → `senderismo_tunnel` → `senderismo_proxy` → `senderismo_web` (funciona desde cualquier celular en el mundo).
- **¿Por qué cambia la URL al reiniciar?**
  - Porque `Quick Tunnel` es un modo gratuito sin cuenta que asigna una URL aleatoria cada vez que arranca el contenedor.
- **¿Cómo tener una URL fija (ej. `https://rutaconamigos.com`) en el futuro?**
  - Comprando un dominio y creando un **Cloudflare Named Tunnel** gratuito con token fijo en `docker-compose.yml`. La arquitectura de tus 3 contenedores no cambia.
- **¿Cómo sabe `visitantes.log` el país y la IP?**
  - Cloudflare inyecta las cabeceras `CF-Connecting-IP` y `CF-IPCountry`, Nginx las reenvía a `senderismo_web` y tu middleware en `Program.cs` las guarda en `./logs/visitantes.log`.

---

## 4. Chuleta rápida de comandos (PowerShell)

| Objetivo | Comando |
| :--- | :--- |
| Entrar a la carpeta del proyecto | `cd C:\GASPAR\baches\RutaConAmigosWeb` |
| Encender todo (sin cambios de código) | `docker compose up -d` |
| Recompilar tras cambios y actualizar | `docker compose up -d --build web; docker compose restart proxy` |
| Obtener URL pública activa (cualquier carpeta) | `docker logs senderismo_tunnel 2>&1 \| Select-String "https://.*\.trycloudflare\.com" \| Select-Object -Last 1` |
| Ver contenedores activos | `docker ps` |
| Ver visitantes en vivo | `Get-Content C:\GASPAR\baches\RutaConAmigosWeb\logs\visitantes.log -Tail 20 -Wait` |
| Ver logs en vivo de la app web | `docker logs -f --tail 50 senderismo_web` |
| Apagar todo y cerrar túnel | `docker compose down` |
