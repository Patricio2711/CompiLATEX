# CompiLATEX

Aplicacion **100% portable** para Windows que permite compilar proyectos LaTeX (`.zip` exportados de Overleaf o archivos `.tex`) de forma local usando `pdflatex`, sin depender de limites de compilacion en la nube.

## Caracteristicas

- **100% portable:** si tu PC no tiene LaTeX instalado, te ofrece en 1 clic descargar **TinyTeX portable** oficial (en la carpeta `.\tex\` junto al ejecutable, **sin permisos de administrador**) desde `github.com/rstudio/tinytex-releases`, o instalar **MiKTeX** en Windows via `winget`.
- **Drag & Drop:** arrastrá un `.zip` de Overleaf o un `.tex` directamente a la ventanita (o hacé clic para buscarlo).
- **Deteccion automatica:** detecta `.\tex\`, MiKTeX, TeX Live o `pdflatex.exe` en el `PATH`, y ubica el archivo `.tex` principal dentro del `.zip`.
- **Pasadas automaticas:** ejecuta 2 pasadas por defecto (y una 3.a automatica si el `.log` indica que faltan ajustar indices o referencias cruzadas).
- **Auto-instalacion de paquetes:** si falta algun paquete `.sty` al usar TinyTeX, lo instala automaticamente con `tlmgr` y reintenta la pasada.

## Uso rapido

1. Descargá y ejecutá `CompiLATEX.exe`.
2. Arrastrá tu `.zip` de Overleaf o `.tex` a la ventanita superior.
3. Hacé clic en **Compilar PDF** (si no tenes LaTeX instalado, elegí **Descargar TinyTeX portable** la primera vez).

## ¿Por que Windows puede mostrar un aviso de SmartScreen?

Al ser una herramienta gratuita y sin firma digital comercial, Windows puede mostrar *"Windows protegio su PC"* la primera vez que abrís el `.exe` (clic en **Mas informacion** -> **Ejecutar de todas formas**). Todo el codigo fuente esta abierto en `CompiLATEX.cs` y podes compilarlo vos mismo desde cero.

## Compilar desde el codigo fuente

Desde PowerShell en la carpeta del proyecto:

```powershell
.\build.ps1
```
