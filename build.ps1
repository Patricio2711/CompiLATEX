# Compila CompiLATEX.exe desde CompiLATEX.cs usando .NET Framework 4.x nativo de Windows.
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    Write-Error "No se encontro csc.exe en $csc"
    exit 1
}

& $csc /nologo /target:winexe /optimize+ `
    /win32icon:"$PSScriptRoot\app.ico" `
    /out:"$PSScriptRoot\CompiLATEX.exe" `
    /r:System.Windows.Forms.dll `
    /r:System.Drawing.dll `
    /r:System.IO.Compression.dll `
    /r:System.IO.Compression.FileSystem.dll `
    "$PSScriptRoot\CompiLATEX.cs"

if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

Write-Output "Compilacion exitosa: $PSScriptRoot\CompiLATEX.exe"
