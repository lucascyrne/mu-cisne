---
name: Correcao Bugs Criticos
overview: "Corrigir três bugs: stacking de poções no banco de dados antigo, comando /organize sem efeito visual, e MuHelper desativado mesmo quando ativo no painel."
todos:
  - id: fix-muhelper
    content: Corrigir ChangeMuHelperStateAction para usar config padrao quando null
    status: pending
  - id: fix-organize-visual
    content: Adicionar notificacao ao cliente no comando /organize
    status: pending
  - id: add-potions-bar
    content: Adicionar pocoes a loja Caren the Barmaid (bar Lorencia)
    status: pending
  - id: update-potion-quantity
    content: Atualizar lojas para vender 100 pocoes
    status: pending
  - id: recreate-db
    content: Recriar banco de dados para aplicar novas definicoes
    status: pending
---

# Plano de Correção: Stacking de Poções, /organize, e MuHelper

## Diagnóstico

### Problema 1: Stacking de Poções

**Causa Raiz**: O banco de dados foi criado ANTES da alteração do `Durability` de 3 para 100 em `Potions.cs`. As definições de itens no banco ainda têm `Durability = 3`, o que limita o stacking conforme verificado em:

```121:122:src/DataModel/ItemExtensions.cs
public static bool CanCompletelyStackOn(this Item item, Item otherItem) => item.IsStackable() && item.IsSameItemAs(otherItem) && (item.Durability + otherItem.Durability) <= item.Definition?.Durability;
```

A lógica `item.Definition?.Durability` vem do banco de dados, não do código-fonte. **Solução**: Recriar o banco de dados.

### Problema 2: /organize Não Funciona Visualmente

**Causa Raiz**: O comando remove e re-adiciona itens internamente, mas NÃO notifica o cliente das mudanças. O `RemoveItemAsync` e `AddItemAsync` do inventário não disparam os plugins de view `IItemRemovedPlugIn` e `IItemAppearPlugIn`.**Solução**: Após reorganizar, enviar atualização completa do inventário ao cliente via `IInventoryViewPlugIn`.

### Problema 3: MuHelper "is disabled"

**Causa Raiz**: O plugin `MuHelperFeaturePlugIn` não está ativado ou sua configuração é `null`. Verificar em [`ChangeMuHelperStateAction.cs`](src/GameLogic/PlayerActions/MuHelper/ChangeMuHelperStateAction.cs):

```23:29:src/GameLogic/PlayerActions/MuHelper/ChangeMuHelperStateAction.cs
var configuration = player.GameContext.FeaturePlugIns.GetPlugIn<MuHelperFeaturePlugIn>()?.Configuration;
if (configuration is null)
{
    await player.InvokeViewPlugInAsync<IShowMessagePlugIn>(p => p.ShowMessageAsync("MU Helper is disabled", MessageType.BlueNormal)).ConfigureAwait(false);
    return;
}
```

Mesmo com plugin ativado no painel, se `Configuration` for `null`, ele retorna "disabled".**Solução**: Garantir que quando `Configuration` for `null`, usar configuração padrão em vez de retornar erro.---

## Tarefas Adicionais Solicitadas

### Lojas com 100 Poções

Modificar [`MerchantStores.cs`](src/Persistence/Initialization/VersionSeasonSix/MerchantStores.cs) para que as poções vendidas tenham quantidade 100.

### Poções no Bar de Lorencia

Adicionar poções à loja de `Caren the Barmaid` em [`MerchantStores.cs`](src/Persistence/Initialization/VersionSeasonSix/MerchantStores.cs).---

## Implementação

### 1. Corrigir MuHelper (ChangeMuHelperStateAction.cs)

Usar configuração padrão quando `Configuration` for `null`:

```csharp
if (configuration is null)
{
    configuration = new MuHelperConfiguration(); // Usar padrão
}
```



### 2. Corrigir /organize (OrganizeChatCommandPlugIn.cs)

Adicionar notificação ao cliente após reorganização usando `IInventoryViewPlugIn` ou notificar item por item.

### 3. Adicionar Poções à Loja do Bar (MerchantStores.cs)

Adicionar ao método `CreateCarenTheBarmaidStore`:

- Small/Medium/Large Healing Potion x100
- Small/Medium/Large Mana Potion x100