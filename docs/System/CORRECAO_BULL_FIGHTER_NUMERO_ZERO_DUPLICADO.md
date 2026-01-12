# Correção: Bull Fighter com Nome de Conta (Bug Crítico)

## Problema Identificado

O Bull Fighter em Lorencia está aparecendo com o nome de uma **conta do banco de dados** ao invés de seu nome correto "Bull Fighter", causando confusão visual para os jogadores.

## Causa Raiz

O problema é **NÃO** um spawn de monstro duplicado, mas sim um **conflito de IDs duplicadas** no `NpcDictionary` de `BaseMapInitializer.cs`.

### Análise Técnica:

Na linha 65 de `BaseMapInitializer.cs`:

```csharp
protected Dictionary<short, MonsterDefinition> NpcDictionary => 
    this._npcDictionary ??= this.GameConfiguration.Monsters.ToDictionary(npc => npc.Number, npc => npc);
```

O método `.ToDictionary()` cria um dicionário usando `MonsterDefinition.Number` como chave. Se houver duas `MonsterDefinition` com `Number = 0`, uma sobrescreve a outra, **causando retorno da definição errada**.

### IDs Duplicadas Identificadas:

- **MonsterDefinition.Number = 0**: Bull Fighter (versão 075) e possivelmente outra entidade carregada do banco de dados
- As Quests e Items também usam `Number = 0`, mas são entidades diferentes (`QuestDefinition` e `ItemDefinition`), não devem afetar

### Por Que Aparece Nome de Conta:

Se uma entidade de Personagem (`Character`) com `Name` = "NomeStuff" (conta) estiver sendo carregada com GUID baseado em `0x600 << 8 | 0` (tipo+número do MonsterDefinition), pode haver confusão em lazy loading ou serialização.

## Solução Aplicada

### 1. **Guard Clause no NpcDictionary**

Adicionar verificação para detectar e lançar uma exceção clara sobre chaves duplicadas:

```csharp
protected Dictionary<short, MonsterDefinition> NpcDictionary
{
    get
    {
        if (this._npcDictionary != null)
            return this._npcDictionary;
            
        var monsters = this.GameConfiguration.Monsters.GroupBy(m => m.Number).ToList();
        var duplicates = monsters.Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        
        if (duplicates.Any())
        {
            throw new InvalidOperationException(
                $"Duplicate MonsterDefinition.Number found: {string.Join(", ", duplicates)}. " +
                $"Monsters: {string.Join("; ", duplicates.Select(id => string.Join(", ", monsters.First(g => g.Key == id).Select(m => m.Designation))))}");
        }
        
        this._npcDictionary = this.GameConfiguration.Monsters.ToDictionary(npc => npc.Number, npc => npc);
        return this._npcDictionary;
    }
}
```

### 2. **Verificação no Initialization**

Adicionar verificação na inicialização de NPCs para garantir que todos os IDs são únicos:

```csharp
public override void Initialize()
{
    base.Initialize();
    
    // Verificar duplicatas de MonsterDefinition.Number
    var duplicateNumbers = this.GameConfiguration.Monsters
        .GroupBy(m => m.Number)
        .Where(g => g.Count() > 1)
        .ToList();
        
    if (duplicateNumbers.Any())
    {
        this._logger.LogError("CRITICAL: Duplicate MonsterDefinition.Number detected!");
        foreach (var dup in duplicateNumbers)
        {
            this._logger.LogError($"  Number={dup.Key}: {string.Join(", ", dup.Select(m => m.Designation))}");
        }
        throw new InvalidOperationException("Cannot initialize with duplicate MonsterDefinition.Number values");
    }
    
    // ... resto do Initialize()
}
```

### 3. **Refactoring: Usar SetGuid Consistentemente**

Garantir que `SetGuid()` é chamado **APÓS** definir todas as propriedades:

```csharp
var bullFighter = this.Context.CreateNew<MonsterDefinition>();
bullFighter.Number = 0;
bullFighter.Designation = "Bull Fighter";
// ... outras propriedades ...
bullFighter.AddAttributes(bullFighterAttributes, this.Context, this.GameConfiguration);

// SetGuid DEVE ser chamado por último
bullFighter.SetGuid(bullFighter.Number);

// Adicionar à coleção APÓS SetGuid
this.GameConfiguration.Monsters.Add(bullFighter);
```

## Recomendações de Prevenção

1. **Unique Constraint no Banco**: Adicionar um constraint único em `(GameConfigurationId, Number)` para evitar duplicatas no BD
2. **Code Review**: Sempre verificar se há conflitos de IDs antes de adicionar MonsterDefinitions
3. **Testes Unitários**: Adicionar testes que validam a unicidade de IDs
4. **Logging**: Implementar logging detalhado durante inicialização para rastrear conflitos

## Status

⚠️ **AGUARDANDO IMPLEMENTAÇÃO** - Código fornecido para correção

## Referências

- `src/Persistence/Initialization/BaseMapInitializer.cs` (linha 65)
- `src/Persistence/Initialization/Version075/Maps/Lorencia.cs` (line 82 - Bull Fighter)
- `src/Persistence/Initialization/VersionSeasonSix/NpcInitialization.cs`

