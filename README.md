# The Learning Child Tale — Razor Pages

Versión migrada del sitio estático **The Learning Child Tale** a **ASP.NET Core Razor Pages** con **SQLite + EF Core**.

Incluye:

- 27 cuentos y 170 párrafos cargados automáticamente en la base de datos.
- Portada con 8 cuentos frecuentes y enlace al catálogo completo.
- Catálogo con búsqueda (`q`) y filtros (`Todos`, `Tradicionales`, `Fábulas`, `Aventuras`, `Fantasía`, `Favoritos`).
- Lector con voz alta (Web Speech API), control de tamaño de letra, cuento anterior/siguiente y relacionados.
- Favoritos guardados en la tabla `Favoritos`, asociados a un visitante anónimo identificado con la cookie `tlct-visitante`.
- Diseño original conservado en `wwwroot/css/style.css`.

---

## Demo en Render

- URL pública: **https://the-learning-child-tale.onrender.com**
- Despliegue automático activado: cada `push` a `main` dispara un sync del Blueprint definido en `render.yaml`.
- Con el plan Free, la instancia se suspende por inactividad; la primera visita después de un rato puede tardar ~50 s en responder.

---

## Requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (probado con 9.0.300).
- Navegador moderno para la lectura en voz alta.
- Opcional: Docker, si quieres probar el mismo contenedor que usa Render.

---

## Ejecutar en local

Desde esta carpeta:

```powershell
dotnet restore
dotnet build
dotnet run
```

Abre la URL que muestra la terminal (con el perfil `http` de `Properties/launchSettings.json` es `http://localhost:5280`).

### Base de datos

La primera vez que arranca, la aplicación:

1. Crea `tlct.db` en la carpeta del proyecto.
2. Crea las tablas `Cuentos`, `Parrafos` y `Favoritos`.
3. Si no hay cuentos, inserta los 27 cuentos y sus párrafos desde `Data/SeedData.cs`.

Para volver a empezar con una base limpia, detén la aplicación y borra:

```powershell
Remove-Item tlct.db, tlct.db-shm, tlct.db-wal -ErrorAction SilentlyContinue
```

### Variables de entorno útiles

```powershell
# Ruta absoluta o relativa de SQLite
$env:DatabasePath = "C:\ruta\a\tlct.db"

# La app respeta PORT (es lo que usa Render)
$env:PORT = 5099
dotnet run --no-launch-profile
```

Si `DatabasePath` es relativa, se resuelve respecto a la carpeta de contenido de la aplicación.

---

## Publicar en Render

Este proyecto se despliega como **Web Service con Docker**, no como sitio estático de GitHub Pages.

### Opción recomendada: Blueprint

1. Sube esta carpeta a un repositorio de GitHub (deben estar `Dockerfile` y `render.yaml` en la raíz).
2. En [Render Dashboard](https://dashboard.render.com/) entra en **Blueprints → New Blueprint**.
3. Conecta el repositorio y elige la rama.
4. Render detecta `render.yaml` y crea el servicio:
   - nombre: `the-learning-child-tale`
   - runtime: Docker
   - plan: Free
   - `dockerfilePath: ./Dockerfile`
   - health check: `/`
   - variables: `ASPNETCORE_ENVIRONMENT=Production` y `DatabasePath=/tmp/tlct.db`
5. Pulsa **Apply** y espera a que el deploy aparezca como **Live**.
6. Abre la URL `https://the-learning-child-tale.onrender.com` (o la que asigne Render).

### Opción manual (sin Blueprint)

1. **New → Web Service** y selecciona el repositorio.
2. Runtime: **Docker**.
3. Plan: **Free**.
4. Dockerfile Path: `./Dockerfile`.
5. Health Check Path: `/`.
6. Environment variables:
   - `ASPNETCORE_ENVIRONMENT = Production`
   - `DatabasePath = /tmp/tlct.db`
7. Create Web Service.

El `Dockerfile` compila con el SDK 9.0, publica en `/app/publish` y ejecuta la DLL con el runtime ASP.NET Core 9.0. `Program.cs` lee `PORT` y enlaza `0.0.0.0` automáticamente.

---

## Persistencia de los favoritos en Render ⚠️

Con el **plan Free**, el sistema de archivos es efímero: `/tmp/tlct.db` se pierde cuando el servicio se reinicia o se redeploya. Los 27 cuentos se vuelven a sembrar solos, pero **los favoritos se borran**.

Para conservarlos:

1. Usa un plan de pago y añade un **Persistent Disk** desde la pestaña **Disk** del servicio:
   - Mount path: `/data`
   - Size: 1 GB es suficiente.
2. Cambia la variable `DatabasePath` a `/data/tlct.db`.

También puedes hacerlo en `render.yaml` (sustituye `plan: free` por un plan de pago):

```yaml
    plan: starter
    disk:
      name: tlct-data
      mountPath: /data
      sizeGB: 1
    envVars:
      - key: ASPNETCORE_ENVIRONMENT
        value: Production
      - key: DatabasePath
        value: /data/tlct.db
```

Un disco persistente solo puede usar **una instancia** y los deploys tienen unos segundos de corte mientras se sustituye la instancia.

Además, los favoritos están ligados a la cookie `tlct-visitante` (HttpOnly, 1 año). Si el visitante borra las cookies, verá el catálogo sin sus favoritos anteriormente guardados.

---

## Comprobación rápida

Endpoints ya verificados con el servidor en Production:

| Ruta | Resultado esperado |
| --- | --- |
| `/` | 8 tarjetas frecuentes y enlace «Ver los 27 cuentos completos» |
| `/Cuentos` | 27 tarjetas |
| `/Cuentos?filtro=Fábulas` | 7 tarjetas |
| `/Cuentos?q=pig` | 1 tarjeta |
| `/Cuentos?q=zzzznada` | aviso `estado-vacio visible`, 0 tarjetas |
| `/Cuento?id=three-little-pigs` | título, párrafos, moral y botón `btn-control` |
| `/Cuento?id=no-existe` | HTTP 404 con «este cuento no existe» |
| `POST /Favorito` | `{"favorito":true}` / `{"favorito":false}` alternando |

---

## Estructura principal

```text
Data/ApplicationDbContext.cs   Contexto EF Core (Cuentos, Parrafos, Favoritos)
Data/SeedData.cs               27 cuentos + 170 párrafos (generado; no editar a mano)
Models/                        Entidades y ViewModel de tarjeta
Services/FavoritoService.cs    Alternar/listar favoritos por visitante
Pages/                         Razor Pages (Index, Cuentos, Cuento, Favorito, Prueba, AcercaDe, Error)
wwwroot/css/style.css          CSS original del sitio
wwwroot/js/site.js             Favoritos por AJAX + revelado al hacer scroll
wwwroot/js/cuento.js           Voz y tamaño de letra del lector
Dockerfile / render.yaml       Despliegue en Render
.github/workflows/ci.yml       Compilación automática en GitHub Actions
```

 Los datos originales están en `...\Programación de Sitios Web\Wilson\javascript\cuentos-data.js`; `SeedData.cs` se generó desde ese archivo.
