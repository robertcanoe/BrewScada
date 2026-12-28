# Prueba el programa tal como se descarga: lo descomprime, lo abre, comprueba que no se abre dos veces y lo cierra.
# En el Windows de la integración continua no hay MongoDB, así que de paso comprueba que se puede usar sin él.
# Uso: probar-paquete.ps1 -Paquete <fichero .zip> -Trabajo <carpeta vacía>
param([Parameter(Mandatory)][string]$Paquete, [Parameter(Mandatory)][string]$Trabajo)
$ErrorActionPreference = 'Stop'

function Esperar([string]$que, [scriptblock]$condicion) {
    foreach ($i in 1..60) {
        if (& $condicion) { return }
        Start-Sleep -Milliseconds 500
    }
    throw "No ha llegado a pasar: $que"
}

Expand-Archive $Paquete $Trabajo
$programa = Join-Path $Trabajo 'BrewScada\BrewScada.exe'
$diario = Join-Path $env:LOCALAPPDATA 'BrewScada\errores.log'

$abierto = Start-Process $programa -PassThru
Esperar 'que se abra la ventana' { $abierto.Refresh(); if ($abierto.HasExited) { throw "Se ha cerrado solo, con el código $($abierto.ExitCode)" }; $abierto.MainWindowTitle -eq 'BrewScada' }
Write-Host "Abierto: $((Get-Item $programa).VersionInfo.ProductName) $((Get-Item $programa).VersionInfo.ProductVersion)"

Esperar 'que se dé cuenta de que no hay MongoDB' { (Test-Path $diario) -and (Select-String -Quiet 'Al conectar con MongoDB' $diario) }
if (Select-String -Quiet 'Fallo inesperado' $diario) { throw (Get-Content -Raw $diario) }

$otro = Start-Process $programa -PassThru
if (-not $otro.WaitForExit(20000)) { throw 'Se ha abierto dos veces' }

$abierto.Refresh()
if (-not $abierto.Responding) { throw 'No responde' }
[void]$abierto.CloseMainWindow()
if (-not $abierto.WaitForExit(20000)) { throw 'No se cierra' }
if ($abierto.ExitCode) { throw "Se ha cerrado con el código $($abierto.ExitCode)" }
Write-Host 'Se abre, funciona sin base de datos, no se abre dos veces y se cierra bien.'
