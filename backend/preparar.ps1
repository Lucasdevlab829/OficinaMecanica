# Executar UMA vez, dentro da pasta backend:
#   powershell -ExecutionPolicy Bypass -File .\preparar.ps1
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

function Executar([string]$comando) {
    Write-Host "> $comando" -ForegroundColor Cyan
    Invoke-Expression $comando
    if ($LASTEXITCODE -ne 0) { throw "Falhou: $comando" }
}

# 1) Pacotes NuGet (1.0.0 sem ValidadorOrdemServico, 1.1.0 completo)
Executar "dotnet pack Oficina.Validacao -c Release '-p:Version=1.0.0' -o FeedNuGetLocal"
Executar "dotnet pack Oficina.Validacao -c Release '-p:Version=1.1.0' -o FeedNuGetLocal"

# 2) Testes e restauracao
Executar "dotnet test Oficina.Validacao.Testes"
Executar "dotnet restore OficinaApi"
Executar "dotnet tool restore"

# 3) Migrations
if (Test-Path "OficinaApi/Migrations") {
    Write-Host "Migrations ja existem; nada a fazer."
} else {
    $arquivo = Join-Path $PSScriptRoot "OficinaApi/Dados/OficinaDbContext.cs"
    $original = [System.IO.File]::ReadAllText($arquivo)
    try {
        # Primeira migration: modelo sem os indices unicos
        $inicial = $original -replace "(?m)^.*// migration-2\r?\n", ""
        [System.IO.File]::WriteAllText($arquivo, $inicial)
        Executar "dotnet ef migrations add CriacaoInicial --project OficinaApi"
    } finally {
        [System.IO.File]::WriteAllText($arquivo, $original)
    }
    # Segunda migration: evolucao do modelo
    Executar "dotnet ef migrations add IndicesUnicos --project OficinaApi"
}

Write-Host "Pronto! Agora: cd OficinaApi ; dotnet run" -ForegroundColor Green
