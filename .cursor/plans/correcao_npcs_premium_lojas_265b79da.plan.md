---
name: Correcao NPCs Premium Lojas
overview: Corrigir os NPCs premium que aparecem como BullFighter usando IDs validos do cliente, adicionar Scroll of Emperor a loja de Lumen, e posicionar lojas premium ao lado de Leo the Helper.
todos:
  - id: fix-init-order
    content: Mover Quest.Initialize() para antes de NpcInitialization em GameConfigurationInitializer.cs
    status: completed
  - id: fix-premium-npcs
    content: Alterar NPCs 669/670 para usar IDs validos 252 e 258 reconhecidos pelo cliente
    status: completed
  - id: update-premium-spawns
    content: Atualizar spawns em Lorencia.cs para novas posicoes 130,128 e 130,130
    status: completed
    dependencies:
      - fix-premium-npcs
  - id: add-scroll-emperor
    content: Adicionar Scroll of Emperor a loja de Lumen The Barmaid
    status: completed
    dependencies:
      - fix-init-order
  - id: test-changes
    content: Testar compilacao e verificar se erros foram corrigidos
    status: in_progress
    dependencies:
      - fix-init-order
      - fix-premium-npcs
      - update-premium-spawns
      - add-scroll-emperor
---

# Plano de Correcao: NPCs Premium e Lojas de Lorencia

## Resumo da Solucao

A abordagem de reutilizar IDs de NPCs validos e viavel. Baseado na analise do protocolo [C2-13-AddNpcsToScope](https://github.com/MUnique/OpenMU/blob/master/docs/Packets/C2-13-AddNpcsToScope_by-server.md):

1. O cliente usa `TypeNumber` (MonsterDefinition.Number) para determinar o modelo visual
2. Podemos usar IDs que existem no cliente Season 6 mas nao estao em uso no servidor
3. Cada NPC pode ter sua propria `MerchantStore` independente

## IDs Disponiveis Identificados

Apos analise do codigo, encontrei IDs no range valido (200-400) que NAO estao em uso:

| ID | Localizacao no Range | Provavelmente no Cliente |

|----|----------------------|--------------------------|

| **252** | Entre Hanzo (251) e Amy (253) | Sim |

| **258** | Entre Elf Soldier (257) e Oracle Layla (259) | Sim |

| 373 | Entre Elite Skill Soldier (372) e outros | Provavelmente |

| 374 | Proximo ao range 370-379 | Provavelmente |

**Recomendacao:** Usar IDs **252** e **258** pois estao em sequencia com NPCs existentes e muito provavelmente existem nos arquivos do cliente Season 6.

---

## Implementacao Detalhada

### Parte 1: Corrigir Ordem de Inicializacao

Alterar [GameConfigurationInitializer.cs](src/Persistence/Initialization/VersionSeasonSix/GameConfigurationInitializer.cs) para mover `Quest` antes de `NpcInitialization`:

```csharp
// Mover Quest.Initialize() para ANTES de NpcInitialization
new Quest(this.Context, this.GameConfiguration).Initialize();
new NpcInitialization(this.Context, this.GameConfiguration).Initialize();
```

**Motivo:** Permite que Scroll of Emperor (item de quest) esteja disponivel quando as lojas forem criadas.

### Parte 2: Atualizar NPCs Premium para IDs Validos

Modificar [NpcInitialization.cs](src/Persistence/Initialization/VersionSeasonSix/NpcInitialization.cs):

**ANTES:**

```csharp
def.Number = 669;
def.Designation = "Premium Master";

def.Number = 670;
def.Designation = "Premium Free Master";
```

**DEPOIS:**

```csharp
def.Number = 252;
def.Designation = "Premium Master";

def.Number = 258;
def.Designation = "Premium Free Master";
```

### Parte 3: Atualizar Posicoes em Lorencia

Modificar [Lorencia.cs](src/Persistence/Initialization/VersionSeasonSix/Maps/Lorencia.cs):

**ANTES:**

```csharp
yield return this.CreateMonsterSpawn(22, this.NpcDictionary[669], 120, 138, Direction.SouthEast);
yield return this.CreateMonsterSpawn(23, this.NpcDictionary[670], 126, 138, Direction.SouthEast);
```

**DEPOIS:**

```csharp
yield return this.CreateMonsterSpawn(22, this.NpcDictionary[252], 130, 128, Direction.SouthEast); // Premium Master
yield return this.CreateMonsterSpawn(23, this.NpcDictionary[258], 130, 130, Direction.SouthEast); // Premium Free Master
```

### Parte 4: Adicionar Scroll of Emperor a Loja de Lumen

Modificar [MerchantStores.cs](src/Persistence/Initialization/VersionSeasonSix/MerchantStores.cs) no metodo `CreateLumenTheBarmaidStore`:

```csharp
// Adicionar ao final da lista de itens:
this.ItemHelper.CreateItem(21, 23, 14, 1, 0), // Scroll of Emperor (Class Change)
```

---

## Arquivos a Modificar

| Arquivo | Modificacao |

|---------|-------------|

| [GameConfigurationInitializer.cs](src/Persistence/Initialization/VersionSeasonSix/GameConfigurationInitializer.cs) | Mover Quest.Initialize() para antes de NpcInitialization |

| [NpcInitialization.cs](src/Persistence/Initialization/VersionSeasonSix/NpcInitialization.cs) | Alterar IDs 669/670 para 252/258 |

| [MerchantStores.cs](src/Persistence/Initialization/VersionSeasonSix/MerchantStores.cs) | Adicionar Scroll of Emperor a loja de Lumen |

| [Lorencia.cs](src/Persistence/Initialization/VersionSeasonSix/Maps/Lorencia.cs) | Atualizar spawns para novos IDs e posicoes |

---

## Sobre o Modelo Visual

O modelo visual exibido pelo cliente depende dos arquivos do cliente MU Online (Monster.txt/.bmd):

- **ID 252:** Provavelmente tera visual proprio definido no cliente Season 6
- **ID 258:** Provavelmente tera visual proprio definido no cliente Season 6

**IMPORTANTE:** Nao e possivel garantir que sera o visual de "Shadow Phantom Soldier/Elfa" sem verificar os arquivos do cliente. O servidor define APENAS o ID - o cliente determina o modelo visual baseado em seus arquivos internos.

**Alternativa se visual nao for adequado:** Podemos usar outros IDs disponiveis como 373 ou 374 que podem ter visuais diferentes.

---

## Blessing Potion

**Status:** Nao foi encontrada na loja atual de Lumen The Barmaid apos analise. Nao ha necessidade de remocao.

---

## Diagrama de Fluxo da Solucao

```mermaid
flowchart TD
    subgraph init [Ordem de Inicializacao]
        Q[Quest.Initialize] --> N[NpcInitialization.Initialize]
        Q --> |Cria| SE[Scroll of Emperor]
        N --> |Usa| SE
    end
    
    subgraph npcs [NPCs Premium]
        OLD1[ID 669 - Invalido] --> NEW1[ID 252 - Valido]
        OLD2[ID 670 - Invalido] --> NEW2[ID 258 - Valido]
    end
    
    subgraph spawn [Spawns Lorencia]
        S1["130,128 - Premium Master (252)"]
        S2["130,130 - Premium Free Master (258)"]
    end
    
    NEW1 --> S1
    NEW2 --> S2
```

---

## Proximos Passos Apos Implementacao

1. Compilar e testar o servidor
2. Verificar no cliente qual modelo visual aparece para IDs 252 e 258
3. Se necessario, ajustar para outros IDs com visual mais adequado
4. Recriar banco de dados para aplicar mudancas de inicializacao