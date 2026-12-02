# proyectogrupalprogra
Proyecto grupal de programación (Alexander, Saul y Santiago): sistema de control de reparaciones de equipos en ASP.NET Web Forms + SQL Server.

## Cómo ejecutarlo en Windows (Visual Studio)

**Necesitan:** Visual Studio 2019 o 2022 con la carga de trabajo *ASP.NET y desarrollo web*, y SQL Server (Express o LocalDB) con SQL Server Management Studio.

1. **Base de datos:** en SSMS abrir y ejecutar (F5) `ProyectoFinal.sql`. Crea la base `BancoUH`, las 6 tablas, los procedimientos almacenados y el usuario `admin` / `1234`.
   (`Login/sql/Login.sql` ya no es obligatorio, pero se puede ejecutar antes o después sin problema).
2. **Conexión:** abrir `Login/Web.config` y cambiar `Data Source=.\SQLEXPRESS` por el nombre del servidor que usan en SSMS
   (por ejemplo `localhost`, `.\SQLEXPRESS` o `(localdb)\MSSQLLocalDB`).
3. **Abrir:** doble clic en `ProyectoGrupal.sln`.
4. **Compilar y ejecutar:** `Compilar → Recompilar solución` y luego **F5**. Se abre `Login.aspx`: pulsar "Ingreso alterno" y entrar con `admin` / `1234`.

Si Visual Studio pide el *.NET Framework 4.7.2 targeting pack*, aceptar la instalación.

## Contenido

| Capa | Dónde |
|---|---|
| Base de datos y procedimientos almacenados | `ProyectoFinal.sql` (y `Login/sql/Login.sql`) |
| Capa de datos | `Login/Datos/` (solo llama procedimientos almacenados con parámetros) |
| Capa lógica | `Login/Logica/` (validaciones y reglas de negocio) |
| Entidades | `Login/Entidades/` |
| Capa de presentación | `Login/*.aspx` + `.aspx.cs`, `Login/Site.Master`, `Login/css/sistema.css` |
| Login | `Login/Login.aspx` + `Login.aspx.cs`, `Login/css/styles.css` |

Páginas: `Login.aspx` → `Inicio.aspx` → `Usuarios.aspx`, `Equipos.aspx`, `Tecnicos.aspx`, `Reparaciones.aspx`, `Asignaciones.aspx`, `DetallesReparacion.aspx`.
Cada página de tabla permite agregar, ver la lista, editar y eliminar. Explicación de las capas en [`Login/README.md`](Login/README.md).

## Pruebas

- `pruebas/PruebasBD.sql`: se puede ejecutar en SSMS después de `ProyectoFinal.sql`; prueba los 25 procedimientos y borra lo que crea.
- Cada vez que se sube algo a GitHub, la pestaña **Actions** compila el proyecto en Windows y prueba la base de datos, las capas y las páginas (`.github/workflows/compilar.yml`).

## Respaldo

La versión anterior (solo login + SQL) quedó guardada en la rama `respaldo-version-1`.
