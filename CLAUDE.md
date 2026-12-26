# NailBook: instrucciones para Claude Code

Sitio web de portafolio para una manicurista: reservas reales, panel de administración y galería. API en ASP.NET Core sobre .NET 10 (`api/`), PostgreSQL 18 y frontend en Next.js (`web/`, aún no creado).

## Antes de escribir código

Lee los documentos de `docs/` que toquen la tarea. Siempre `05-convenciones.md`; además `02-arquitectura.md`, `04-roadmap.md`, `06-seguridad.md` y `08-herramientas.md` según el caso. Si la tarea contradice un documento, detente y pregunta.

## Cómo trabajar

- Habla en español. Código, commits y nombres en inglés.
- Haz solo la tarea pedida. No empieces la siguiente etapa.
- Antes de una tarea de más de un archivo, propón un plan corto y espera aprobación.
- Trabaja en una rama `feature/` o `fix/`. No hagas commits directos en `main`, no fusiones ramas y no abras PR sin que te lo pidan.
- Commits pequeños con Conventional Commits.
- Si una decisión no está en `docs/`, preséntala con sus opciones y deja que Fabián decida.

## Reglas de .NET

- Trabaja dentro de `api/`: ahí aplica `global.json`. Fuera se puede usar otro SDK.
- `net10.0` se define solo en `api/Directory.Build.props`.
- Fija los paquetes de EF Core y ASP.NET en 10.x (`dotnet add package ... --version`).
- Archivos en UTF-8 sin BOM.

## Seguridad (el repositorio es público)

- Nunca escribas secretos, cadenas de conexión reales, datos personales ni rutas locales.
- La cadena de conexión va en `dotnet user-secrets` en local y en variables de entorno fuera.
- No debilites una regla de `06-seguridad.md` para que algo funcione.

## Comprobar antes de terminar

- Compila y ejecuta las pruebas que existan.
- No digas que algo funciona si no lo ejecutaste. Indica qué no pudiste probar y el comando para que Fabián lo pruebe.

## Cierre de cada tarea

Entrega un resumen en español con:

1. Qué hiciste y qué archivos cambiaron.
2. Por qué así, y qué alternativa descartaste.
3. Qué comprobaste y qué falta por probar.
4. Tres preguntas que Fabián debería poder responder sobre este cambio (sin las respuestas, hasta que las pida).
