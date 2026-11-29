# Login del proyecto grupal

Página de inicio de sesión del proyecto (Alexander, Saul y Santiago).

## Lo que ya está hecho

| Archivo | Qué es |
|---|---|
| `index.html` | Versión estática (solo HTML/CSS) del login, sirve para ver el diseño en el navegador sin Visual Studio. |
| `Login.aspx` | La misma página convertida a **ASP.NET Web Forms** con controles de servidor (`txtUsuario`, `txtContrasena`, `btnAcceder`, `lblMensaje`). |
| `Login.aspx.cs` | Código del botón **Acceder**: valida que no estén vacíos los campos, compara con un usuario de prueba y guarda `Session["Usuario"]`. |
| `Login.aspx.designer.cs` | Declaración de los controles (lo genera Visual Studio). |
| `css/styles.css` | Estilos: tarjeta inicial "¿Tienes cuenta institucional?", formulario de "Ingreso alterno", mensajes de éxito/error. |
| `img/` | Logo, favicon, fondo e ícono de Office 365. |
| `sql/Login.sql` | Script para que la base de datos `BancoUH` soporte el login (ver abajo). |

Funcionamiento actual:
1. Se muestra la tarjeta inicial. "Ingreso alterno" abre el formulario (`#ingreso`).
2. Al pulsar **Acceder** se valida contra el usuario de prueba **`admin` / `1234`** (está fijo en el código, todavía **no** usa la base de datos).
3. Muestra un mensaje verde si es correcto o rojo si es incorrecto.

## Lo que falta

- [ ] Crear el proyecto en Visual Studio (**ASP.NET Web Application (.NET Framework) → Web Forms**) con namespace `ProyectoGrupal` y agregar estos archivos. Aquí solo están los archivos de la página, no el `.csproj` ni el `Web.config`.
- [ ] Conectar el login con la base de datos `BancoUH` (pasos abajo).
- [ ] Crear la página principal (`Inicio.aspx`) y redirigir ahí después del login.
- [ ] Botones sin función todavía: "Ingresa aquí" (cuenta institucional), "¿Olvidó su contraseña?", Office 365, idioma y aviso de cookies.
- [ ] Opcional: guardar la contraseña con hash (SHA-256) en vez de texto plano.

## Cómo conectarlo con la base de datos (`ProyectoFinal.sql`)

La base de datos de nuestro compañero (`ProyectoFinal.sql`, en la raíz del repo) usa la base **`BancoUH`** en SQL Server. La tabla `Usuarios` solo tiene `Nombre`, `CorreoElectronico` y `Telefono`, **no tiene usuario ni contraseña**, por eso hace falta el script `sql/Login.sql`.

### 1. Preparar la base de datos

En SQL Server Management Studio:
1. Si no existe, crear la base: `CREATE DATABASE BancoUH;`
2. Ejecutar `ProyectoFinal.sql` (crea tablas y procedimientos).
   > Ojo: los primeros procedimientos de Usuarios (`ConsultarUsuario`, `IngresarUsuario`, `BorrarUsuario`, `ModificarUsuario`) no tienen `GO` entre ellos, así que SQL Server da error si se ejecutan todos juntos. Hay que poner `GO` después de cada `END` o ejecutarlos uno por uno.
3. Ejecutar `Login/sql/Login.sql`. Agrega las columnas `NombreUsuario` y `Contrasena`, crea el procedimiento `ValidarLogin` y el usuario de prueba `admin` / `1234`.

### 2. Cadena de conexión en `Web.config`

Dentro de `<configuration>` agregar (cambiar `Data Source` por el servidor de cada uno, p. ej. `localhost`, `.\SQLEXPRESS` o `(localdb)\MSSQLLocalDB`):

```xml
<connectionStrings>
  <add name="BancoUH"
       connectionString="Data Source=localhost;Initial Catalog=BancoUH;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Si usan usuario de SQL en vez de Windows: `...;User ID=sa;Password=SU_CLAVE` en lugar de `Integrated Security=True`. **No suban contraseñas reales al repo.**

En el proyecto hay que agregar la referencia **System.Configuration** (Referencias → Agregar referencia).

### 3. Cambiar `Login.aspx.cs` para usar la base de datos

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
