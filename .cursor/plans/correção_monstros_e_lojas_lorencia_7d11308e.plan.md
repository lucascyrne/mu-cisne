---
name: Correção Monstros e Lojas Lorencia
overview: "Correcao de bug critico: monstros spawnando dentro da cidade de Lorencia devido a override incorreto de CreateMonsterSpawns(), correcao do NPC Wandering Merchant Zyro, e expansao das lojas com itens uteis."
todos:
  - id: remove-monster-spawns
    content: REMOVER metodo CreateMonsterSpawns() de VersionSeasonSix/Maps/Lorencia.cs
    status: pending
  - id: fix-zyro-npc
    content: Alterar NPC 568 de NpcDialog para Merchant em NpcInitialization.cs
    status: pending
    dependencies:
      - remove-monster-spawns
  - id: create-zyro-store
    content: Criar CreateWanderingMerchantZyroStore() em MerchantStores.cs
    status: pending
    dependencies:
      - fix-zyro-npc
  - id: expand-lumen-store
    content: Expandir CreateLumenTheBarmaidStore() com itens de progressao
    status: pending
    dependencies:
      - remove-monster-spawns
  - id: rebuild-database
    content: Compilar e reconstruir banco de dados para aplicar mudancas
    status: pending
    dependencies:
      - create-zyro-store
      - expand-lumen-store
---

# Plano de Correcao: Monstros e Lojas de Lorencia

## Diagnostico ATUALIZADO

### Problema 1: Monstros (Bull Fighter) aparecendo dentro da cidade com nomes de personagens

**CAUSA RAIZ IDENTIFICADA:** O metodo `CreateMonsterSpawns()` foi adicionado incorretamente ao arquivo `VersionSeasonSix/Maps/Lorencia.cs` com coordenadas erradas que fazem monstros aparecerem DENTRO da cidade.**Evidencia do Git Diff:**

```csharp
// ADICIONADO INCORRETAMENTE (sobrescreve classe base)
protected override IEnumerable<MonsterSpawnArea> CreateMonsterSpawns()
{
    // Bull Fighter - coordenadas ERRADAS: X=180-240, Y=200-244
    yield return this.CreateMonsterSpawn(120, this.NpcDictionary[000], 180, 240, 200, 244, 45);
    // ... outras coordenadas erradas
}
```

**Coordenadas corretas (Version075 - classe base):**

```csharp
// X=135-240, Y=020-088 - area SUL FORA da cidade
yield return this.CreateMonsterSpawn(120, this.NpcDictionary[000], 135, 240, 020, 088, 45);
```

O bar de Lorencia fica aproximadamente em coordenadas (128, 133), que esta DENTRO da area Y=200-244 definida erroneamente.**Sobre os nomes de personagens:** Os monstros aparecem com nomes de outros personagens da conta possivelmente devido a um bug de cache ou sincronizacao do cliente/banco de dados. Apos corrigir os spawns e reconstruir o banco, isso deve ser resolvido.**SOLUCAO:** Remover completamente o metodo `CreateMonsterSpawns()` do arquivo `VersionSeasonSix/Maps/Lorencia.cs` para herdar o comportamento correto da classe base.---

### Problema 2: Wandering Merchant Zyro (NPC 568) com dialogo quebrado

**Causa:** `NpcWindow.NpcDialog` exige dialogo especifico no cliente. Se nao existir, exibe apenas dialogo generico de quest.**Solucao:** Alterar para `NpcWindow.Merchant` e criar loja.---

### Problema 3: Lumen the Barmaid com itens limitados

**Situacao:** Loja tem apenas 7 itens (pocoes basicas).**Solucao:** Expandir com itens uteis para progressao.---

## Arquivos a Modificar

| Arquivo | Modificacao ||---------|-------------|| [Lorencia.cs](src/Persistence/Initialization/VersionSeasonSix/Maps/Lorencia.cs) | **REMOVER** metodo `CreateMonsterSpawns()` || [NpcInitialization.cs](src/Persistence/Initialization/VersionSeasonSix/NpcInitialization.cs) | Alterar NPC 568 para Merchant || [MerchantStores.cs](src/Persistence/Initialization/VersionSeasonSix/MerchantStores.cs) | Criar loja Zyro + expandir Lumen |---

## Implementacao

### Etapa 1: Remover CreateMonsterSpawns() de Lorencia.cs (CRITICO)

Remover completamente linhas 27-54 do arquivo:

```csharp
// REMOVER TODO ESTE BLOCO:
/// <inheritdoc/>
protected override IEnumerable<MonsterSpawnArea> CreateMonsterSpawns()
{
    // Bull Fighter - spawn outside city walls only (south area)
    yield return this.CreateMonsterSpawn(120, this.NpcDictionary[000], 180, 240, 200, 244, 45);
    // ... (todo o metodo)
}
```

Isso fara o arquivo herdar `CreateMonsterSpawns()` da classe base `Version095d.Maps.Lorencia` que herda de `Version075.Maps.Lorencia` com as coordenadas corretas.

### Etapa 2: Corrigir Wandering Merchant Zyro (NPC 568)

Em `NpcInitialization.cs`, alterar:

```csharp
def.NpcWindow = NpcWindow.Merchant;  // Era NpcDialog
def.MerchantStore = this.CreateWanderingMerchantZyroStore(def.Number);
```



### Etapa 3: Criar loja do Wandering Merchant Zyro

Em `MerchantStores.cs`, criar metodo com itens raros:

- Jewels (Bless, Soul, Chaos, Life)
- Scrolls de skill
- Itens de evento

### Etapa 4: Expandir CreateLumenTheBarmaidStore

Adicionar:

- Consumiveis (stacks de 100)
- Itens de evento (Archangel, Blood Bone, Devils Eye/Key)
- Scrolls/Orbs de habilidades
- Equipamentos basicos (+0 a +3)

### Etapa 5: Reconstruir Banco de Dados

1. Parar servidor
2. Excluir banco de dados
3. Reiniciar para recriar dados

---

## Verificacao

1. Compilar: `dotnet build -c Release`
2. Confirmar que monstros NAO aparecem mais dentro da cidade