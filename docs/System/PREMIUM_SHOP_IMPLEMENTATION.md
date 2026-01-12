# Sistema de Lojas Premium - Documentação

## 🎯 Visão Geral

Foram implementadas duas lojas especiais em Lorencia:

### 1. **Premium Master (NPC #350)** 
- **Localização:** Lorencia (130, 145)
- **Moeda:** Atualmente usa Souls (implementação de Cash será feita no futuro)
- **Itens:** Asas de 3ª classe (nível 15) + Equipamentos TOP (Dragon/Silk sets)
- **Objetivo:** Loja premium de alto nível para jogadores endgame

### 2. **Premium Free Master (NPC #351)**
- **Localização:** Lorencia (135, 145)  
- **Moeda:** Souls
- **Itens:** Asas de 1ª e 2ª classe (nível 1) + Equipamentos MID-GAME (Spirit/Guardian/Silk sets)
- **Objetivo:** Loja acessível para jogadores em progressão

---

## 💰 Sistema de Preços

### Implementação Atual
```
BuyNpcItemAction.cs
  ↓
ItemPriceCalculator.CalculateFinalBuyingPrice()
  ↓
Calcula baseado em: raridade, level, opções
  ↓
Player.TryRemoveMoney() → Usa Souls
```

### Estrutura de Custo
Os preços são **calculados automaticamente** com base em:
- **Drop Level**: Nível de drop do item (quanto maior, mais caro)
- **Durability**: Durabilidade do item
- **Item Options**: Opções especiais (Luck, Damage, etc.)
- **Item Level**: Nível do item (para asas/equipamentos)

**Exemplo de preços estimados:**
- Asa 1ª classe Lv1: ~100k-200k Souls
- Asa 2ª classe Lv1: ~300k-500k Souls
- Asa 3ª classe Lv15: ~5M-10M Souls (endgame)
- Dragon Helm +3: ~500k-1M Souls

---

## 🔄 Implementação Futura - Sistema de Cash

### Arquitetura Proposta

Para implementar compras com **Cash** (moeda externa):

#### Passo 1: Adicionar campo "CurrencyType" ao NPC
```csharp
public enum CurrencyType
{
    Souls = 0,
    Cash = 1
}

// Adicionar a MonsterDefinition
public CurrencyType? AcceptedCurrency { get; set; }
```

#### Passo 2: Estender BuyNpcItemAction
```csharp
private bool CheckMoney(Player player, Item item, MonsterDefinition npc)
{
    var price = this._priceCalculator.CalculateFinalBuyingPrice(item);
    
    // Se NPC aceita Cash
    if (npc.AcceptedCurrency == CurrencyType.Cash)
    {
        return player.TryRemoveCash((int)price);
    }
    
    // Senão, usa Souls (padrão)
    return player.TryRemoveMoney((int)price);
}
```

#### Passo 3: Adicionar propriedade Cash ao Player
```csharp
public class Player
{
    public long Cash { get; set; }
    
    public bool TryRemoveCash(int amount)
    {
        if (this.Cash >= amount)
        {
            this.Cash -= amount;
            return true;
        }
        return false;
    }
}
```

#### Passo 4: Adicionar sincronização de Cash
- Criar `IUpdateCashPlugIn` similar a `IUpdateMoneyPlugIn`
- Sincronizar cash no banco de dados quando jogador desconecta
- Enviar cash ao cliente quando conecta

#### Passo 5: Atualizar Premium Shop
```csharp
{
    var def = this.Context.CreateNew<MonsterDefinition>();
    def.Number = 350;
    def.Designation = "Premium Master";
    def.NpcWindow = NpcWindow.Merchant;
    def.ObjectKind = NpcObjectKind.PassiveNpc;
    def.MerchantStore = this.CreatePremiumShopStore(def.Number);
    def.AcceptedCurrency = CurrencyType.Cash;  // ← Novo
    this.GameConfiguration.Monsters.Add(def);
    def.SetGuid(def.Number);
}
```

### Fluxo Completo de Compra com Cash

```
1. Player clica em item da Premium Shop
   ↓
2. BuyNpcItemAction.BuyItemAsync()
   ↓
3. Verifica npc.AcceptedCurrency
   ├─ Se Cash: player.TryRemoveCash()
   └─ Se Souls: player.TryRemoveMoney()
   ↓
4. Item adicionado ao inventário
   ↓
5. IUpdateCashPlugIn notifica cliente
   ↓
6. Persistência ao salvar character
```

---

## 📊 Arquivos Modificados

| Arquivo | Alteração |
|---------|-----------|
| `NpcInitialization.cs` | Adicionado NPC #351 "Premium Free Master" |
| `MerchantStores.cs` | Criado `CreatePremiumFreeShopStore()` |
| `Maps/Lorencia.cs` | Adicionado spawn do NPC #351 |

---

## ✅ Status Atual

- ✅ Premium Shop com asas de 3ª classe + equipamentos TOP
- ✅ Premium Free Shop com asas de 1ª/2ª classe + equipamentos MID-GAME
- ✅ Ambas funcionam com Souls (moeda padrão)
- ⏳ Sistema de Cash (implementação futura)

---

## 🛠️ Próximos Passos Recomendados

1. **Testar as lojas** em game antes de implementar cash
2. **Ajustar preços** se necessário (ItemPriceCalculator)
3. **Implementar sistema de Cash** seguindo a arquitetura proposta
4. **Adicionar interface Web** para gerenciar Cash dos jogadores
5. **Adicionar Log** de compras premium para auditoria

---

## 📝 Notas Técnicas

- As asas são itens do **Grupo 12** (Group = 12 em ItemGroups)
- Os equipamentos usam números de set existentes (Dragon=1, Spirit=13, Guardian=14, Silk=11)
- O cálculo automático de preço é feito pelo `ItemPriceCalculator` com base no `DropLevel`
- A moeda padrão "Money" é armazenada em `Player.Money` (tipo `long`)

---

Desenvolvido em: 2026-01-11

