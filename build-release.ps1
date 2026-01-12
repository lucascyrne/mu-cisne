# Script para compilar OpenMU em Release evitando OutOfMemoryException
# Este script compila o SourceGenerator primeiro, depois o resto do projeto

param(
    [switch]$Autostart = $false,
    [switch]$ResolveIP = $false
)

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$slnPath = "$scriptDir\src\MUnique.OpenMU.sln"
$srcGenPath = "$scriptDir\src\Persistence\SourceGenerator\MUnique.OpenMU.Persistence.SourceGenerator.csproj"
$startupPath = "$scriptDir\src\Startup\MUnique.OpenMU.Startup.csproj"

Write-Host "[COMPILADOR] Iniciando compilacao de OpenMU em Release..." -ForegroundColor Cyan
Write-Host ""

# Passo 1: Compilar SourceGenerator isoladamente
Write-Host "[1/2] Compilando SourceGenerator..." -ForegroundColor Yellow
dotnet build $srcGenPath -c Release --no-restore -m:1
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERRO] Erro ao compilar SourceGenerator" -ForegroundColor Red
    exit 1
}

# Passo 2: Compilar o resto com menos paralelismo para economizar memória
Write-Host ""
Write-Host "[2/2] Compilando projeto principal..." -ForegroundColor Yellow
dotnet build $slnPath -c Release --no-restore -m:1
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERRO] Erro ao compilar projeto" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "[OK] Compilacao concluida com sucesso!" -ForegroundColor Green

# Se for autostart, rodar o servidor
if ($Autostart) {
    Write-Host ""
    Write-Host "[SERVIDOR] Iniciando..." -ForegroundColor Cyan
    
    if ($ResolveIP) {
        dotnet run -p $startupPath --configuration Release -- -autostart -resolveIP:loopback
    } else {
        dotnet run -p $startupPath --configuration Release -- -autostart
    }
}
