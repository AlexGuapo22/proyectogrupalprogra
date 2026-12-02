# Prueba de punta a punta: levanta el sitio en IIS Express y lo usa como un navegador.
# Uso (desde la raiz del repo):  powershell -ExecutionPolicy Bypass -File pruebas\PruebasWeb.ps1 [-Puerto 8085]
param([int]$Puerto = 8085)

$ErrorActionPreference = 'Stop'
$base = "http://localhost:$Puerto"
$sitio = (Resolve-Path "$PSScriptRoot\..\Login").Path
$script:fallos = 0

function Ok($texto)    { Write-Host "OK     $texto" }
function Fallo($texto) { Write-Host "FALLO  $texto"; $script:fallos++ }

function Revisar($condicion, $texto) { if ($condicion) { Ok $texto } else { Fallo $texto } }

function Oculto($html, $nombre) {
    if ($html -match "id=""$nombre"" value=""([^""]*)""") { return $Matches[1] }
    return ''
}

# Hace un postback de Web Forms copiando __VIEWSTATE y __EVENTVALIDATION de la pagina anterior.
function Postback($url, $paginaAnterior, $campos) {
    $cuerpo = @{
        '__VIEWSTATE'          = Oculto $paginaAnterior '__VIEWSTATE'
        '__VIEWSTATEGENERATOR' = Oculto $paginaAnterior '__VIEWSTATEGENERATOR'
        '__EVENTVALIDATION'    = Oculto $paginaAnterior '__EVENTVALIDATION'
        '__EVENTTARGET'        = ''
        '__EVENTARGUMENT'      = ''
    }
    foreach ($k in $campos.Keys) { $cuerpo[$k] = $campos[$k] }
    return (Invoke-WebRequest "$base/$url" -Method Post -Body $cuerpo -WebSession $script:sesion -UseBasicParsing).Content
}

function Obtener($url) {
    return (Invoke-WebRequest "$base/$url" -WebSession $script:sesion -UseBasicParsing).Content
}

# ---------- Levantar IIS Express ----------
$iis = "$env:ProgramFiles\IIS Express\iisexpress.exe"
if (-not (Test-Path $iis)) { $iis = "${env:ProgramFiles(x86)}\IIS Express\iisexpress.exe" }
if (-not (Test-Path $iis)) { throw "No se encontro IIS Express." }

$proceso = Start-Process $iis -ArgumentList "/path:$sitio", "/port:$Puerto", "/clr:v4.0" -PassThru -WindowStyle Hidden
try {
    $listo = $false
    for ($i = 0; $i -lt 30 -and -not $listo; $i++) {
        Start-Sleep -Seconds 1
        try { Invoke-WebRequest "$base/Login.aspx" -UseBasicParsing | Out-Null; $listo = $true } catch { }
    }
    if (-not $listo) { throw "El sitio no respondio en $base" }

    $script:sesion = New-Object Microsoft.PowerShell.Commands.WebRequestSession

    # 1) Sin sesion, las paginas mandan al login
    $html = Obtener 'Usuarios.aspx'
    Revisar ($html -match 'Ingreso alterno') 'Sin iniciar sesion, Usuarios.aspx redirige al login'

    # 2) Login incorrecto
    $login = Obtener 'Login.aspx'
    $html = Postback 'Login.aspx' $login @{ txtUsuario = 'admin'; txtContrasena = 'mala'; btnAcceder = 'Acceder' }
    Revisar ($html -match 'incorrectos') 'Login con contrasena incorrecta muestra error'

    # 3) Login correcto -> Inicio.aspx
    $login = Obtener 'Login.aspx'
    $html = Postback 'Login.aspx' $login @{ txtUsuario = 'admin'; txtContrasena = '1234'; btnAcceder = 'Acceder' }
    Revisar ($html -match 'Bienvenido, Administrador') 'Login admin/1234 entra a Inicio.aspx'

    # 4) Todas las paginas cargan sin error
    $paginas = @{
        'Inicio.aspx' = 'Bienvenido'; 'Usuarios.aspx' = 'Lista de usuarios'; 'Equipos.aspx' = 'Lista de equipos';
        'Tecnicos.aspx' = 'Lista de t'; 'Reparaciones.aspx' = 'Lista de reparaciones';
        'Asignaciones.aspx' = 'Lista de asignaciones'; 'DetallesReparacion.aspx' = 'Lista de detalles'
    }
    foreach ($p in $paginas.Keys) {
        try {
            $html = Obtener $p
            Revisar (($html -match $paginas[$p]) -and -not ($html -match 'Server Error|mensaje-error')) "La pagina $p carga sin errores"
        } catch { Fallo "La pagina $p carga sin errores ($($_.Exception.Message))" }
    }

    # 5) Agregar un tecnico desde el formulario
    $pag = Obtener 'Tecnicos.aspx'
    $html = Postback 'Tecnicos.aspx' $pag @{
        'ctl00$MainContent$hfId' = '0'; 'ctl00$MainContent$txtNombre' = 'Tecnico Web'
        'ctl00$MainContent$txtEspecialidad' = 'Redes'; 'ctl00$MainContent$btnGuardar' = 'Agregar'
    }
    Revisar (($html -match 'agregado correctamente') -and ($html -match 'Tecnico Web')) 'Formulario de Tecnicos agrega un registro y aparece en la tabla'

    # 6) Validacion: equipo sin datos
    $pag = Obtener 'Equipos.aspx'
    $html = Postback 'Equipos.aspx' $pag @{
        'ctl00$MainContent$hfId' = '0'; 'ctl00$MainContent$txtTipo' = ''; 'ctl00$MainContent$txtModelo' = ''
        'ctl00$MainContent$ddlUsuario' = '0'; 'ctl00$MainContent$btnGuardar' = 'Agregar'
    }
    Revisar ($html -match 'mensaje-error') 'Formulario de Equipos vacio muestra mensaje de error'

    # 7) Usuario con correo invalido
    $pag = Obtener 'Usuarios.aspx'
    $html = Postback 'Usuarios.aspx' $pag @{
        'ctl00$MainContent$hfId' = '0'; 'ctl00$MainContent$txtNombre' = 'Web'; 'ctl00$MainContent$txtCorreo' = 'malo'
        'ctl00$MainContent$txtTelefono' = ''; 'ctl00$MainContent$txtNombreUsuario' = ''; 'ctl00$MainContent$txtContrasena' = ''
        'ctl00$MainContent$btnGuardar' = 'Agregar'
    }
    Revisar ($html -match 'formato v') 'Formulario de Usuarios rechaza un correo invalido'

    # 8) Cerrar sesion
    $pag = Obtener 'Inicio.aspx'
    $html = Postback 'Inicio.aspx' $pag @{ '__EVENTTARGET' = 'ctl00$lnkSalir' }
    Revisar ($html -match 'Ingreso alterno') 'Cerrar sesion vuelve al login'
    $html = Obtener 'Inicio.aspx'
    Revisar ($html -match 'Ingreso alterno') 'Despues de cerrar sesion ya no se puede entrar a Inicio.aspx'
}
finally {
    Stop-Process -Id $proceso.Id -Force -ErrorAction SilentlyContinue
}

Write-Host ""
if ($script:fallos -gt 0) { Write-Host "Pruebas web fallidas: $script:fallos"; exit 1 }
Write-Host "TODAS LAS PRUEBAS WEB PASARON"
