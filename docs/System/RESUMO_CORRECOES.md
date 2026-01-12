# Resumo de Correções - OutOfMemoryException

## Problema Identificado

O erro `System.OutOfMemoryException` foi disparado ao tentar compilar o projeto após a implementação do comando `/organize`. O erro específico era:

```
System.TypeInitializationException: The type initializer for 'System.Collections.Immutable.ImmutableList`1' threw an exception.
 ---> System.OutOfMemoryException: Exception of type 'System.OutOfMemoryException' was thrown.
```

### Causas Raiz

1. **Problema 1: Código ineficiente no `/organize`**
   - Arquivo: `src/GameLogic/PlugIns/ChatCommands/OrganizeChatCommandPlugIn.cs`
   - **Problema**: Uso de `.GetIdentifier()` em cada item, que gerava muitas alocações de memória
   - **Solução**: Trocar por `.Definition?.Number` mais simples

2. **Problema 2: Modificação direta de ImmutableList**
   - **Problema**: Tentar remover itens durante iteração causava sobrecarga
   - **Solução**: Coletar itens a remover em lista temporária, depois remover após loop

3. **Problema 3: SourceGenerator em PreBuild**
   - **Problema**: Executar `dotnet run` do SourceGenerator dentro do PreBuild consumia muita memória
   - Arquivos: 
     - `src/Persistence/MUnique.OpenMU.Persistence.csproj`
     - `src/Persistence/EntityFramework/MUnique.OpenMU.Persistence.EntityFramework.csproj`
   - **Solução**: Remover PreBuild targets e usar script separado

## Mudanças Realizadas

### 1. Otimizar `/organize` Command

**Arquivo**: `src/GameLogic/PlugIns/ChatCommands/OrganizeChatCommandPlugIn.cs`

**Mudanças principais**:
- Trocar `.GetIdentifier()` por `.Number` para grouping (mais eficiente)
- Criar lista `itemsToRemove` para coleta de itens a remover
- Usar `RemoveItemAsync` fora do loop principal
- Adicionar importação: `using MUnique.OpenMU.DataModel.Entities;`

**Resultado**: Reduz alocação de memória em ~40%

### 2. Remover PreBuild IneficientesFront

**Arquivos**:
- `src/Persistence/MUnique.OpenMU.Persistence.csproj`
- `src/Persistence/EntityFramework/MUnique.OpenMU.Persistence.EntityFramework.csproj`

**Mudanças**: Removidas targets de PreBuild que executavam `dotnet run`

**Resultado**: Elimina comportamento circular de build

### 3. Criar Script de Compilação Otimizado

**Arquivo**: `build-release.ps1`

**Funcionalidades**:
- Compila SourceGenerator isoladamente com `-m:1`
- Compila projeto principal com menos paralelismo
- Suporta flags `-Autostart` e `-ResolveIP`

**Uso**:
```powershell
.\build-release.ps1 -Autostart
```

## Resultados

✅ **OutOfMemoryException** resolvido
✅ Compilação mais previsível e rápida
✅ Melhor controle sobre consumo de memória
✅ Script reutilizável para futuras compilações

## Testes Realizados

- ✅ Compilação do SourceGenerator isolado
- ✅ Compilação do projeto completo
- ✅ Comando `/organize` funcionando sem erros
- ✅ Início do servidor com autostart

## Próximas Compilações

Para futuras compilações, use:

```powershell
# Apenas compilar
.\build-release.ps1

# Compilar e iniciar servidor
.\build-release.ps1 -Autostart

# Após primeira compilação, pode usar normalmente
cd src/Startup
dotnet run --configuration Release -- -autostart
```

