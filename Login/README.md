# Login del proyecto grupal

Página de inicio de sesión del proyecto (Alexander, Saul y Santiago).

## Cómo abrir y ejecutar

1. En SQL Server Management Studio, ejecutar `ProyectoFinal.sql` y después `Login/sql/Login.sql` (ver sección de la base de datos más abajo).
2. Abrir **`ProyectoGrupal.sln`** (raíz del repo) con Visual Studio 2019 o 2022 con la carga de trabajo *ASP.NET y desarrollo web*.
3. Abrir `Login/Web.config` y cambiar `Data Source` por el servidor de cada uno (el mismo que usan en SSMS).
4. Presionar **F5**. Abre `Login.aspx`: entrar a "Ingreso alterno" con `admin` / `1234`.

Si Visual Studio pide instalar el *.NET Framework 4.7.2 targeting pack*, aceptar, o cambiar la versión en Proyecto → Propiedades → Aplicación → Plataforma de destino.

## Lo que ya está hecho

| Archivo | Qué es |
|---|---|
| `index.html` | Versión estática (solo HTML/CSS) del login, sirve para ver el diseño en el navegador sin Visual Studio. |
| `Login.aspx` | La misma página convertida a **ASP.NET Web Forms** con controles de servidor (`txtUsuario`, `txtContrasena`, `btnAcceder`, `lblMensaje`). |
| `Login.aspx.cs` | Código del botón **Acceder**: valida que no estén vacíos los campos, llama al procedimiento `ValidarLogin` de la base `BancoUH` y guarda `Session["UsuarioID"]` y `Session["Usuario"]`. |
| `Login.aspx.designer.cs` | Declaración de los controles (lo genera Visual Studio). |
| `css/styles.css` | Estilos: tarjeta inicial "¿Tienes cuenta institucional?", formulario de "Ingreso alterno", mensajes de éxito/error. |
| `img/` | Logo, favicon, fondo e ícono de Office 365. |
| `Entidades/`, `Datos/`, `Logica/` | Arquitectura en capas (ver sección *Capas del proyecto*). `Login.aspx.cs` ahora solo llama a `UsuarioLogica.IniciarSesion`. |
| `ProyectoGrupal.csproj` | Proyecto de Visual Studio (ASP.NET Web Forms, .NET Framework 4.7.2). Se abre desde `ProyectoGrupal.sln`. |
| `Web.config` | Cadena de conexión `BancoUH` (cambiar `Data Source` según cada PC). |
| `sql/Login.sql` | Script para que la base de datos `BancoUH` soporte el login (ver abajo). |

Funcionamiento actual:
1. Se muestra la tarjeta inicial. "Ingreso alterno" abre el formulario (`#ingreso`).
2. Al pulsar **Acceder** se valida contra la base de datos con el usuario de prueba **`admin` / `1234`** (ahora se valida contra la tabla `Usuarios` de `BancoUH`).
3. Muestra un mensaje verde si es correcto o rojo si es incorrecto.

## Lo que falta

- [x] Proyecto de Visual Studio (`ProyectoGrupal.sln` en la raíz del repo, proyecto en `Login/ProyectoGrupal.csproj`).
- [x] Conectar el login con la base de datos `BancoUH` (ya está en `Login.aspx.cs` y `Web.config`; pasos de preparación abajo).
- [x] Página principal (`Inicio.aspx`): después del login se entra ahí.
- [x] Capa de presentación: una página por tabla (`Usuarios`, `Equipos`, `Tecnicos`, `Reparaciones`, `Asignaciones`, `DetallesReparacion`) con su `.aspx`, `.aspx.cs` y estilos en `css/sistema.css`. Todas usan la plantilla `Site.Master` (menú y cerrar sesión) y piden haber iniciado sesión.
- [ ] Botones sin función todavía: "Ingresa aquí" (cuenta institucional), "¿Olvidó su contraseña?", Office 365, idioma y aviso de cookies.
- [ ] Opcional: guardar la contraseña con hash (SHA-256) en vez de texto plano.

## Capas del proyecto

```
Presentación   Login.aspx / Login.aspx.cs  (y las páginas que falten)
     │  usa
Lógica         Logica/    validaciones y reglas de negocio, mensajes para el usuario
     │  usa
Datos          Datos/     procedimientos almacenados con parámetros (SqlClient)
     │  usa
Entidades      Entidades/ clases simples: Usuario, Equipo, Tecnico, Reparacion, Asignacion, DetalleReparacion
```

Cada tabla tiene su pareja `XxxDatos` / `XxxLogica` con los mismos métodos: `Listar()`, `ObtenerPorId(id)`, `Agregar(x)`, `Modificar(x)`, `Eliminar(id)`.
Las páginas **solo** deben hablar con las clases `...Logica`, nunca con `Datos` ni con SQL.

Ejemplo desde una página:

```csharp
using ProyectoGrupal.Entidades;
using ProyectoGrupal.Logica;

try
{
    new EquipoLogica().Agregar(new Equipo { TipoEquipo = "Laptop", Modelo = "HP", UsuarioID = 2 });
    MostrarMensaje("Equipo guardado.", true);
}
catch (NegocioException ex)   // el mensaje ya está listo para mostrarse
{
    MostrarMensaje(ex.Message, false);
}
```

Reglas de negocio incluidas:

| Clase | Reglas |
|---|---|
| `UsuarioLogica` | Nombre obligatorio, correo con formato válido, teléfono de 7 a 15 dígitos (opcional). Nombre de usuario y contraseña van juntos (mín. 4 caracteres) y el nombre de usuario no se puede repetir. |
| `EquipoLogica` | Tipo (máx. 50) y modelo obligatorios; el usuario dueño debe existir. |
| `TecnicoLogica` | Nombre obligatorio; especialidad opcional. |
| `ReparacionLogica` | El equipo debe existir; fecha de solicitud obligatoria y no futura; estado: `Pendiente`, `En proceso`, `Finalizada` o `Cancelada` (se cambian en `EstadosValidos`). Incluye `CambiarEstado(id, estado)`. |
| `AsignacionLogica` | Reparación y técnico deben existir; la fecha no puede ser anterior a la solicitud; no se asigna a reparaciones finalizadas/canceladas; no se repite el mismo técnico en la misma reparación. |
| `DetalleReparacionLogica` | La reparación debe existir; descripción máx. 255; la fecha de fin no puede ser anterior a la de inicio. |

Los errores de SQL Server (llaves foráneas, duplicados, conexión) se convierten en `NegocioException` con un mensaje claro.

> Las carpetas `Entidades`, `Datos` y `Logica` ya están incluidas en `ProyectoGrupal.csproj`. Si agregan archivos nuevos desde Visual Studio, se incluyen solos.

## Cómo conectarlo con la base de datos (`ProyectoFinal.sql`)

La base de datos de nuestro compañero (`ProyectoFinal.sql`, en la raíz del repo) usa la base **`BancoUH`** en SQL Server. La tabla `Usuarios` solo tiene `Nombre`, `CorreoElectronico` y `Telefono`, **no tiene usuario ni contraseña**, por eso hace falta el script `sql/Login.sql`.

### 1. Preparar la base de datos

En SQL Server Management Studio:
1. Si no existe, crear la base: `CREATE DATABASE BancoUH;`
2. Ejecutar `ProyectoFinal.sql` (crea tablas y procedimientos).
   > `ProyectoFinal.sql` ya trae los `GO` necesarios y crea la base `BancoUH` si no existe.
3. Ejecutar `Login/sql/Login.sql`. Agrega las columnas `NombreUsuario` y `Contrasena`, crea el procedimiento `ValidarLogin`, reemplaza `IngresarUsuario` y `ConsultarUsuario` por versiones compatibles con esas columnas y crea el usuario de prueba `admin` / `1234`.

### 2. Cadena de conexión en `Web.config`

Ya viene incluida en `Login/Web.config` (cambiar `Data Source` por el servidor de cada uno, p. ej. `localhost`, `.\SQLEXPRESS` o `(localdb)\MSSQLLocalDB`):

```xml
<connectionStrings>
  <add name="BancoUH"
       connectionString="Data Source=localhost;Initial Catalog=BancoUH;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Si usan usuario de SQL en vez de Windows: `...;User ID=sa;Password=SU_CLAVE` en lugar de `Integrated Security=True`. **No suban contraseñas reales al repo.**

La referencia a **System.Configuration** ya está en el proyecto.

### 3. `Login.aspx.cs` (ya hecho en este repo)

Esto ya está aplicado en `Login.aspx.cs`; queda como referencia de cómo funciona:

Agregar arriba:

```csharp
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
```

Borrar las constantes `UsuarioValido` / `ContrasenaValida` y reemplazar el `if (usuario == UsuarioValido && ...)` por:

```csharp
string cadena = ConfigurationManager.ConnectionStrings["BancoUH"].ConnectionString;

using (SqlConnection conexion = new SqlConnection(cadena))
using (SqlCommand comando = new SqlCommand("ValidarLogin", conexion))
{
    comando.CommandType = CommandType.StoredProcedure;
    comando.Parameters.AddWithValue("@NombreUsuario", usuario);
    comando.Parameters.AddWithValue("@Contrasena", contrasena);

    try
    {
        conexion.Open();
        using (SqlDataReader lector = comando.ExecuteReader())
        {
            if (lector.Read())
            {
                Session["UsuarioID"] = lector["UsuarioID"];
                Session["Usuario"]   = lector["Nombre"].ToString();
                MostrarMensaje("¡Bienvenido, " + lector["Nombre"] + "!", true);
                // Response.Redirect("Inicio.aspx");
            }
            else
            {
                MostrarMensaje("Usuario o contraseña incorrectos.", false);
            }
        }
    }
    catch (SqlException)
    {
        MostrarMensaje("No se pudo conectar con la base de datos.", false);
    }
}
```

Se usan parámetros (`@NombreUsuario`, `@Contrasena`) y el procedimiento almacenado para evitar inyección SQL; no armen la consulta concatenando texto.

### 4. Probar

Ejecutar con F5, entrar a "Ingreso alterno" y usar `admin` / `1234`. Si sale el error de conexión, revisar el `Data Source` del `Web.config` y que el servicio de SQL Server esté encendido.
