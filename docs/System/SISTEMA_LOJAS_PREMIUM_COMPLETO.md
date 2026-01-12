# Sistema Completo de Lojas Premium - MU Online Season 6e3

## 📋 Visão Geral

Sistema de 4 lojas NPC especializadas criado com NPCs dedicados, cada um com propósito e inventário distintos:

1. **Premium Free Merchant (NPC 252)** - Equipamentos mid-game +9
2. **Premium Cash Merchant (NPC 258)** - Equipamentos end-game +11~+13
3. **Progression Merchant (NPC 373)** - Itens intermediários e joias
4. **Wings Merchant (NPC 374)** - Asas Level 1 e Level 2

---

## 🗺️ Localização

Todos os NPCs estão posicionados em **Lorencia**, próximo a "Leo the Helper":

| NPC                   | ID  | Coordenadas | Designação            |
| --------------------- | --- | ----------- | --------------------- |
| Premium Free Merchant | 252 | 130, 128    | Premium Free Merchant |
| Premium Cash Merchant | 258 | 130, 130    | Premium Cash Merchant |
| Progression Merchant  | 373 | 128, 128    | Progression Merchant  |
| Wings Merchant        | 374 | 128, 130    | Wings Merchant        |

---

## 🛍️ Loja 1: Premium Free Merchant (NPC 252)

**Propósito:** Equipamentos de progressão mid-game (+9) para jogadores gratuitos

### Armaduras (+9 com Luck)

#### Dark Wizard - Legendary Set

- Legendary Helm +9+Luck
- Legendary Armor +9+Luck
- Legendary Pants +9+Luck
- Legendary Gloves +9+Luck
- Legendary Boots +9+Luck

#### Dark Knight - Dragon Set

- Dragon Helm +9+Luck
- Dragon Armor +9+Luck
- Dragon Pants +9+Luck
- Dragon Gloves +9+Luck
- Dragon Boots +9+Luck

#### Fairy Elf - Divine Set

- Divine Helm +9+Luck
- Divine Armor +9+Luck
- Divine Pants +9+Luck
- Divine Gloves +9+Luck
- Divine Boots +9+Luck

### Armas (+9 com Luck e Skill)

- Legendary Staff +9+Luck+Skill
- Staff of Destruction +9+Luck+Skill
- Sword of Salamander +9+Luck+Skill
- Dark Breaker +9+Luck+Skill
- Great Reign Crossbow +9+Luck+Skill
- Bone Blade +9+Luck+Skill

### Acessórios

- Ring of Ice +0
- Pendant of Lightning +0
- Ring of Poison +0
- Pendant of Ability +0

### Event Items (Essenciais para Progressão)

**Scroll of Archangel Series:**

- Scroll of Archangel +1
- Scroll of Archangel +2
- Scroll of Archangel +3

**Blood Bone Series:**

- Blood Bone +1
- Blood Bone +2
- Blood Bone +3

**Devils Eye Series:**

- Devils Eye +1
- Devils Eye +2
- Devils Eye +3

**Devils Key Series:**

- Devils Key +1
- Devils Key +2
- Devils Key +3

### Consumíveis

- Small Healing Potion x100
- Medium Healing Potion x100
- Large Healing Potion x100
- Small Mana Potion x100
- Medium Mana Potion x100
- Large Mana Potion x100
- Antidote x100
- Town Portal Scroll

---

## 💎 Loja 2: Premium Cash Merchant (NPC 258)

**Propósito:** Equipamentos end-game premium (+11~+13) para monetização e jogadores premium

### Armaduras End-Game (+11~+13)

#### Dark Wizard - Grand Soul Set (+12)

- Grand Soul Helm +12
- Grand Soul Armor +12
- Grand Soul Pants +12
- Grand Soul Gloves +12
- Grand Soul Boots +12

#### Dark Knight - Dragon Knight Set (+13)

- Dragon Knight Helm +13
- Dragon Knight Armor +13
- Dragon Knight Pants +13
- Dragon Knight Gloves +13
- Dragon Knight Boots +13

#### Fairy Elf - Divine Set (+11)

- Divine Helm +11
- Divine Armor +11
- Divine Pants +11
- Divine Gloves +11
- Divine Boots +11

### Armas Premium (+11~+13 com Luck)

- Staff of Kundun +12+Luck
- Dark Breaker +13+Luck
- Saint Crossbow +11+Luck

### Wings Level 2 (Premium)

- Wings of Dragon
- Wings of Soul
- Wings of Despair
- Wings of Spirits
- Wings of Darkness

---

## 📊 Loja 3: Progression Merchant (NPC 373)

**Propósito:** Itens intermediários que conectam lojas iniciante ↔ premium

### Armaduras Mid-Tier (+7 com Luck)

#### Dark Wizard - Legendary Set

- Legendary Helm +7+Luck
- Legendary Armor +7+Luck
- Legendary Pants +7+Luck
- Legendary Gloves +7+Luck
- Legendary Boots +7+Luck

#### Dark Knight - Dragon Set

- Dragon Helm +7+Luck
- Dragon Armor +7+Luck
- Dragon Pants +7+Luck
- Dragon Gloves +7+Luck
- Dragon Boots +7+Luck

### Armas Mid-Tier (+7 com Luck)

- Legendary Staff +7+Luck
- Sword of Salamander +7+Luck
- Great Reign Crossbow +7+Luck

### Joias (Controle de Economia)

- Jewel of Bless (Group 14, Number 13)
- Jewel of Soul (Group 14, Number 14)
- Jewel of Chaos (Group 12, Number 15)
- Jewel of Life (Group 14, Number 16)

### Itens Utilitários

- Town Portal Scroll
- Horn of Dinorant

---

## 🪶 Loja 4: Wings Merchant (NPC 374)

**Propósito:** Loja dedicada a asas de todas as classes e níveis

### Wings Level 1 (Free)

- Wings of Elf +0
- Wings of Heaven +0
- Wings of Satan +0
- Wings of Curse +0
- Cape of Fighter +0

### Wings Level 2 (Premium)

- Wings of Spirits
- Wings of Soul
- Wings of Dragon
- Wings of Darkness
- Wings of Despair

---

## 🔧 Implementação Técnica

### Arquivos Modificados

#### 1. `src/Persistence/Initialization/VersionSeasonSix/NpcInitialization.cs`

Adicionados NPCs 373 e 374:

```csharp
{
    var def = this.Context.CreateNew<MonsterDefinition>();
    def.Number = 373;
    def.Designation = "Progression Merchant";
    def.NpcWindow = NpcWindow.Merchant;
    def.ObjectKind = NpcObjectKind.PassiveNpc;
    def.MerchantStore = this.CreateEconomyStore((short)def.Number);
    this.GameConfiguration.Monsters.Add(def);
    def.SetGuid(def.Number);
}

{
    var def = this.Context.CreateNew<MonsterDefinition>();
    def.Number = 374;
    def.Designation = "Wings Merchant";
    def.NpcWindow = NpcWindow.Merchant;
    def.ObjectKind = NpcObjectKind.PassiveNpc;
    def.MerchantStore = this.CreateWingsStore((short)def.Number);
    this.GameConfiguration.Monsters.Add(def);
    def.SetGuid(def.Number);
}
```

Renomeados NPCs 252 e 258:

- 252: "Premium Master" → "Premium Free Merchant"
- 258: "Premium Free Master" → "Premium Cash Merchant"

#### 2. `src/Persistence/Initialization/VersionSeasonSix/MerchantStores.cs`

Criados 3 novos métodos:

- `CreateEconomyStore(short number)` - Loja intermediária
- `CreateWingsStore(short number)` - Loja de asas
- `CreatePremiumCashStore(short number)` - Loja premium end-game

Atualizado método existente:

- `CreatePremiumFreeShopStore(short number)` - Equipamentos +9

#### 3. `src/Persistence/Initialization/VersionSeasonSix/Maps/Lorencia.cs`

Adicionados spawns para 373 e 374:

```csharp
yield return this.CreateMonsterSpawn(24, this.NpcDictionary[373], 128, 128, Direction.SouthEast); // Progression Merchant
yield return this.CreateMonsterSpawn(25, this.NpcDictionary[374], 128, 130, Direction.SouthEast); // Wings Merchant
```

---

## ⚖️ Regras de Balanceamento

| Critério        | Free Shop | Economy | Cash Shop | Evento/Craft |
| --------------- | --------- | ------- | --------- | ------------ |
| **Max Upgrade** | +10       | +9      | +13       | +15          |
| **Luck Option** | Sim       | Sim     | Sim       | Sim          |
| **Excellent**   | Não       | Não     | Não       | Sim          |
| **Moeda**       | Zen       | Zen     | Zen       | N/A          |

---

## 📝 Guia de Manutencão

### Adicionar Novo Item a uma Loja

1. Abra `src/Persistence/Initialization/VersionSeasonSix/MerchantStores.cs`
2. Localize o método da loja desejada (ex: `CreatePremiumFreeShopStore`)
3. Adicione uma linha com `CreateItem` ou `CreateSetItem`
4. Exemplo:
   ```csharp
   this.ItemHelper.CreateSetItem(45, 21, ItemGroups.Helm, null, 9, 0, true), // Great Dragon Helm +9+Luck
   ```

### Estrutura de IDs de Grupos de Itens

```
ItemGroups.Helm       = Group 7
ItemGroups.Armor      = Group 8
ItemGroups.Pants      = Group 9
ItemGroups.Gloves     = Group 10
ItemGroups.Boots      = Group 11
ItemGroups.Wings      = Group 12
ItemGroups.Staff      = Group 5
ItemGroups.Swords     = Group 0
ItemGroups.Crossbows  = Group 4
ItemGroups.Rings      = Group 10
ItemGroups.Pendants   = Group 9
```

### Método para Criar Itens

```csharp
// Criar armadura/item equipável
ItemHelper.CreateSetItem(
    itemSlot,      // slot 0, 1, 2, ... (posição no inventário da loja)
    setNumber,     // número do set (ex: 3 para Legendary)
    ItemGroup,     // tipo (Helm, Armor, etc)
    targetExcellentOption, // atributo excellent (null = nenhum)
    level,         // nível do item
    optionLevel,   // nível de opção (0 = sem opção)
    luck           // true se tem luck option
)

// Criar arma
ItemHelper.CreateWeapon(
    itemSlot,
    ItemGroup.Staff,  // grupo
    number,        // ID do item
    level,
    optionLevel,
    luck,
    skill,         // true se tem skill
    targetExcellentOption
)

// Criar item genérico
ItemHelper.CreateItem(itemSlot, itemId, groupId, stackSize, level)
```

---

## 📊 Análise de Economia

### Fluxo de Progressão Esperado

```
Iniciante (Lv 1-40)
    ↓
Loja Iniciante (não listada, presumida existente)
    ↓
Progression Merchant (373) - Lv 40-100
    ↓
Premium Free Merchant (252) - Lv 100-200+
    ↓
Premium Cash Merchant (258) - Lv 200-400
    ↓
Crafting/Eventos - +14/+15
```

### Controle de Joias

- **Jewel of Bless:** Disponível em 3 lojas (controle)
- **Jewel of Soul:** Disponível em 3 lojas (controle)
- **Jewel of Chaos:** Disponível apenas em Progression (raro)
- **Jewel of Life:** Disponível apenas em Progression (muito raro)

Isso garante que joias raras sejam realmente valiosas e não causem inflação de mercado.

---

## 🔄 Versionamento e Futuro

### Possíveis Expandições

1. **Wings Level 3:** Implementar após Season 6 completa
2. **Montarias:** Adicionar Dark Horse/Pets em loja específica
3. **Itens Cosméticos:** Criar loja separada para transformações/anéis
4. **Limite de Compra:** Implementar system de daily limit para joias (balance)

### Notas para Desenvolvimento

- IDs 252, 258, 373, 374 foram selecionados por estarem livres
- IDs acima de 400 (tipo 669, 670 anteriores) não são reconhecidos pelo cliente
- Todos os sets de armadura existem no código base
- Todas as armas listadas verificadas em `Items/Weapons.cs`

---

## ✅ Checklist de Validação

- [x] NPCs 252, 258 renomeados
- [x] NPCs 373, 374 criados
- [x] 4 lojas com inventários distintos
- [x] Armaduras do plan adicionadas (+9 e +11~+13)
- [x] Armas do plan adicionadas
- [x] Acessórios do plan adicionados
- [x] Event items essenciais adicionados
- [x] Asas Level 1 e 2 adicionadas
- [x] Joias para controle de economia
- [x] Spawns em Lorencia atualizados
- [x] Documentação completa

---

## 📞 Suporte e Manutenção

Para dúvidas sobre:

- **Estrutura de item:** Consulte `ItemGroups` enum
- **Novos itens:** Verifique `Items/Armors.cs`, `Items/Weapons.cs`, `Items/Wings.cs`
- **Balanceamento:** Analise `GameConfigurationInitializer.cs` para rates
- **Preços:** Consulte `ItemPriceCalculator.cs`

---

**Última Atualização:** January 2026
**Versão:** 1.0 - Implementação Completa
