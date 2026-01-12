# Guia de Compilação - OpenMU

## Problema: OutOfMemoryException

Ao tentar compilar o projeto com `dotnet build` ou `dotnet run`, você pode encontrar o erro:
```
System.OutOfMemoryException: Exception of type 'System.OutOfMemoryException' was thrown.
```

Este erro ocorre porque o MSBuild tenta executar o SourceGenerator durante o PreBuild, o que consome muita memória.

## Solução: Script de Compilação Otimizado

Use o script `build-release.ps1` que compila em etapas, economizando memória:

### Compilar apenas (sem rodar servidor)

```powershell
cd 'C:\Projects\workspace\OpenMU'
.\build-release.ps1
```

### Compilar e iniciar servidor automaticamente

```powershell
cd 'C:\Projects\workspace\OpenMU'
.\build-release.ps1 -Autostart
```

### Compilar, iniciar servidor e resolver IP para localhost

```powershell
cd 'C:\Projects\workspace\OpenMU'
.\build-release.ps1 -Autostart -ResolveIP
```

## Como Funciona

O script executa os seguintes passos:

1. **Compilar SourceGenerator isoladamente** com `-m:1` (1 processo)
   - Evita que múltiplos processos consume muita memória

2. **Compilar o projeto principal** com `-m:1`
   - Usa menos paralelismo para economizar recursos

3. **Iniciar servidor** (opcional com `-Autostart`)

## Configurações de Memória

- `-m:1` - Usa apenas 1 processo de compilação paralelo (economiza memória)
- `--no-restore` - Pula o restore de NuGet (já foi feito)
- `--no-incremental` - Força recompilação completa do SourceGenerator

## Dicas de Performance

Se ainda tiver problemas de memória:

1. **Feche outros aplicativos** que consomem muita RAM (navegadores, IDEs, etc)
2. **Limpe o cache de build**:
   ```powershell
   dotnet clean 'C:\Projects\workspace\OpenMU\src\MUnique.OpenMU.sln'
   ```
3. **Use Debug em vez de Release** (mais rápido, menos otimizações):
   ```powershell
   # Edite o script e troque 'Release' por 'Debug'
   ```

## Próximas Execuções

Após a primeira compilação bem-sucedida, você pode usar comandos normais:

```powershell
cd 'C:\Projects\workspace\OpenMU\src\Startup'
dotnet run --configuration Release -- -autostart
```

Isto funciona porque o SourceGenerator já foi compilado.

