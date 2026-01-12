# Sistema de Lojas e NPCs

## Visão Geral

OpenMU implementa um sistema de lojas de NPCs (Merchant) onde jogadores podem comprar itens. O sistema atual utiliza **Souls** como moeda única.

## Sistema de Pagamento Atual

### Implementação
- **Classe:** `BuyNpcItemAction.cs`
- **Método:** `BuyItemAsync(Player player, byte slot)`
- **Verificação:** `private bool CheckMoney(Player player, Item item)`
- **Dedução:** `player.TryRemoveMoney((int)price)`

### Cálculo de Preços
- **Classe:** `ItemPriceCalculator`
- **Fórmula:** Baseada em `DropLevel`, `Durability`, `ItemOptions`
- **Moeda:** Automaticamente Souls (Money)

### Limitações Atuais
- ❌ Apenas Souls (sem suporte a Cash)
- ❌ Sem diferenciação de moeda por NPC
- ❌ Preços calculados automaticamente (sem configuração manual)

## Criando Lojas Personalizadas

### 1. Criar o Método de Loja

```csharp
private ItemStorage CreateMyCustomStore(short number)
{
    List<Item> itemList = new ()
    {
        // Consumíveis
        this.ItemHelper.CreatePotion(0, 1, 100, 0), // Small HP Potion x100
        
        // Equipamentos
        this.ItemHelper.CreateSetItem(1, 1, ItemGroups.Helm, null, 3, 1, true), // Helm +3+4+L
        
        // Armas
        this.ItemHelper.CreateWeapon(2, ItemGroups.Staff, 0, 3, 1, true, false, null), // Staff +3+4+L
    };

    var storage = this.CreateMerchantStore(itemList);
    storage.SetGuid(number);
    return storage;
}
```

### 2. Definir o NPC em NpcInitialization.cs

```csharp
{
    var def = this.Context.CreateNew<MonsterDefinition>();
    def.Number = 999; // ID único
    def.Designation = "My Custom Merchant";
    def.NpcWindow = NpcWindow.Merchant; // Importante!
    def.ObjectKind = NpcObjectKind.PassiveNpc;
    def.MerchantStore = this.CreateMyCustomStore(def.Number);
    def.SetGuid(def.Number);
    this.GameConfiguration.Monsters.Add(def);
}
```

### 3. Spawnar o NPC em um Mapa

```csharp
// Em Maps/Lorencia.cs (CreateNpcSpawns)
yield return this.CreateMonsterSpawn(50, this.NpcDictionary[999], 100, 100, Direction.South);
```

## Padrões de Itens Recomendados

### ItemSlot (índice único)
Cada item em uma loja deve ter um `ItemSlot` único (0, 1, 2, ...):

```csharp
this.ItemHelper.CreateSetItem(0, 1, ItemGroups.Helm, ...) // slot 0
this.ItemHelper.CreateSetItem(1, 1, ItemGroups.Armor, ...) // slot 1
this.ItemHelper.CreateSetItem(2, 1, ItemGroups.Pants, ...) // slot 2
```

### Equipamentos por Nível

**+0 a +3:**
- `optionLevel = 1` (Option +4)
- `luck = true` (Luck +4)

**+4 a +6:**
- `optionLevel = 2` (Option +5)
- `luck = true` (Luck +5)

**+7:**
- `optionLevel = 2` (Option +5 ou +7)
- `luck = true` (Luck +5)
- `skill = true` (quando aplicável)

### Consumíveis

Sempre em stacks de 100 (exceto itens especiais):

```csharp
this.ItemHelper.CreatePotion(10, 1, 100, 0) // 100 Small HP Potions
```

## Arquitetura Futura: Sistema de Cash

### Proposta de Implementação

1. **Adicionar campo ao NPC:**
```csharp
public enum CurrencyType { Souls = 0, Cash = 1 }
public CurrencyType? AcceptedCurrency { get; set; }
```

2. **Estender BuyNpcItemAction:**
```csharp
private bool CheckMoney(Player player, Item item)
{
    var price = this._priceCalculator.CalculateFinalBuyingPrice(item);
    if (npc.AcceptedCurrency == CurrencyType.Cash)
        return player.TryRemoveCash((int)price);
    return player.TryRemoveMoney((int)price);
}
```

3. **Adicionar campo ao Player:**
```csharp
public long Cash { get; set; }
public bool TryRemoveCash(int amount) { ... }
```

4. **Sincronizar ao desconectar**

## Referências

- `BuyNpcItemAction.cs` - Lógica de compra
- `ItemPriceCalculator` - Cálculo de preços
- `ItemHelper.cs` - Métodos de criação de itens
- `MerchantStores.cs` - Lojas implementadas
- `NpcInitialization.cs` - Definição de NPCs

