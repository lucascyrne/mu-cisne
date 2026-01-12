# Guia Rápido - NPCs de Lorencia Season 6.3

## ⚠️ Resolução do Erro: `ArgumentException: An item with the same key has already been added. Key: 254`

### Problema
NPC 254 foi redefinido em VersionSeasonSix quando já existia em Version075.

### Solução Aplicada ✅
- Removida definição duplicada do NPC 254 em VersionSeasonSix/NpcInitialization.cs
- NPC 254 "Pasi The Mage" é herdado automaticamente de Version075
- Apenas `CreatePasiTheMageStore()` é sobrescrito em Season 6 (override permitido)

---

## Mapa Visual - NPCs em Lorencia

```
              LORENCIA MAP
    
         ┌─────────────────────┐
         │                     │
    ┌────┤     [Marlon]        │
    │    │  (Spawn 22)  ┌──────┴─────────────────────┐
    │    │              │                            │
    │    │  ┌───────────┴────────────────────────┐   │
    │    │  │ [Alex] [Pasi] [Baz]  [Elf Lala]   │   │
    │    │  │ (Sp16) (Sp17) (Sp18)  (Sp19)      │   │
    │    │  │                                    │   │
    │    │  │  [Guard] [Lumen]                  │   │
    │    │  │  (Sp20)  (Sp21)                   │   │
    │    │  │                                    │   │
    │    │  │  [Chaos Master]                   │   │
    │    │  │  (Spawn 23)                       │   │
    │    │  │                                    │   │
    │    │  │  [Item Merchant]                  │   │
    │    │  │  (Spawn 24)                       │   │
    │    │  │                                    │   │
    │    │  │  [Zyro] (Wandering)               │   │
    │    │  │  (Spawn 26)                       │   │
    │    │  │                                    │   │
    │    │  │  [Premium Master]                 │   │
    │    │  │  (Spawn 27)                       │   │
    │    │  │  [Premium Free Master]            │   │
    │    │  │  (Spawn 28)                       │   │
    │    │  │                                    │   │
    │    │  └────────────────────────────────────┘   │
    │    │                                            │
    └────┴────────────────────────────────────────────┘
```

---

## Tabela de Referência - NPCs Ativos em Lorencia

### ⭐ NPCs Principais (com Loja)

| Spawn | NPC | Nome | X,Y | Loja | Herança |
|-------|-----|------|-----|------|---------|
| 16 | 230 | Alex | 62,130 | Spear Weapons | S6 |
| **17** | **254** | **Pasi The Mage** ⭐ | **122,110** | **Scrolls Iniciais** | V075 |
| 18 | 240 | Baz The Vault Keeper | 96,129 | Vault Storage | V075 |
| 19 | 242 | Elf Lala | 174,129 | Elf Equipment | V075 |
| 21 | 255 | Lumen the Barmaid | 132,165 | Poções | V075 |
| **27** | **669** | **Premium Master** ⭐⭐ | **130,145** | **Premium (+0 a +3)** | S6 |
| **28** | **670** | **Premium Free Master** ⭐⭐ | **135,145** | **Free Premium (+0 a +9 Exc)** | S6 |

### 🛡️ NPCs Secundários (Não vendem)

| Spawn | NPC | Nome | X,Y | Tipo | Herança |
|-------|-----|------|-----|------|---------|
| 20 | 249 | Berdysh Guard | 130,128 | Guard | V075 |
| 22 | 229 | Marlon | 136,88 | Quest NPC | S6 |
| 23 | 375 | Chaos Card Master | 132,161 | Chaos | S6 |
| 24 | 543 | Item Merchant | 141,143 | Merchant | S6 |
| 26 | 568 | Zyro (Wandering) | 131,139 | Merchant | S6 |

---

## Checklist - Adicionar Novo NPC/Loja

### ✅ Procedimento Correto

```
1. [ ] Verificar se NPC já existe em Version075 ou Version095d
       └─ Se SIM: apenas sobrescrever a loja em Season6
       └─ Se NÃO: definir novo NPC em NpcInitialization.cs

2. [ ] Criar método de loja em MerchantStores.cs
       └─ protected override ItemStorage CreateMeuNpcStore(short number)
       └─ Retornar storage com `.SetGuid(number)`

3. [ ] Fazer spawn em Maps/Lorencia.cs CreateNpcSpawns()
       └─ Adicionar yield return this.CreateMonsterSpawn()
       └─ Incluir comentário descritivo

4. [ ] Testar compilação (dotnet build)

5. [ ] Verificar banco de dados para duplicatas
```

---

## Estrutura de Herança - NPCs

```csharp
// Version075 define NPCs base
NPC 240-255 (Merchants, Guards, etc.)

    ↓ HERDA ↓

// Version095d herda de 075
(sem novas adições de NPCs)

    ↓ HERDA ↓

// VersionSeasonSix estende com novos NPCs
NPC 226, 229-233, 256-257, 375, 543, 568, 669, 670
```

### Regra de Ouro 🎯
**Nunca redefina um NPC que já existe em uma versão anterior!**
Se precisar alterar a loja, sobrescreva o método de loja, não o NPC.

---

## Items nos Lojas Premium

### Premium Master (NPC 669) - 48 Items

#### Consumíveis (x100 cada)
```
✓ Small Healing Potion
✓ Medium Healing Potion
✓ Large Healing Potion
✓ Small Mana Potion
✓ Medium Mana Potion
✓ Large Mana Potion
✓ Antidote
✓ Town Portal Scroll
```

#### Itens de Evento
```
✓ Scroll of Archangel (+1)
✓ Blood Bone (+1)
✓ Devils Eye (+1)
✓ Devils Key (+1)
```

#### Scrolls de Classe
```
✓ Scroll of Wizardry Enhance (Dark Wizard)
✓ Scroll of Gigantic Storm (Dark Knight)
✓ Chain Lightning Parchment (Elf)
```

#### Equipamentos (+0, +1, +2, +3)
```
Dark Wizard/Dark Lord
├─ Dragon Helm
├─ Dragon Armor
└─ Staff of Resurrection

Dark Knight
├─ Dragon Armor
└─ Double Blade

Elf
├─ Wind Helm
├─ Wind Armor
└─ Bluewing Crossbow
```

#### Asas (+15)
```
✓ Wing of Storm
✓ Wing of Eternal
✓ Wing of Illusion
✓ Wing of Ruin
✓ Cape of Emperor
```

---

### Premium Free Master (NPC 670) - 58 Items

#### Consumíveis (x100 cada)
```
✓ [Mesmos do Premium]
✓ Scrolls de Evento
```

#### Asas Level 1 (TODAS as 7 classes)
```
✓ Wings of Elf Lv1
✓ Wings of Heaven Lv1
✓ Wings of Satan Lv1
✓ Wings of Spirits Lv1
✓ Wings of Soul Lv1
✓ Wings of Dragon Lv1
✓ Wings of Darkness Lv1
```

#### Equipamentos Progressivos
```
Cada classe tem 4 progressões:

Dark Wizard/Dark Lord (Spirit Set)
├─ +0 (base)
├─ +3 (intermediário)
├─ +6 Excellent
└─ +9 Excellent

Dark Knight (Guardian Set)
├─ +0 (base)
├─ +3 (intermediário)
├─ +6 Excellent
└─ +9 Excellent

Elf (Silk Set)
├─ +0 (base)
├─ +3 (intermediário)
├─ +6 Excellent
└─ +9 Excellent
```

---

## FAQ - NPCs e Lojas

### P: Por que NPC 254 estava dando erro?
**R:** Porque foi redefinido em Season 6 quando já existia em Version075. Version095d e Season 6 herdam tudo automaticamente.

### P: Posso alterar itens de um NPC herdado?
**R:** ✅ SIM! Sobrescreva o método de loja com `override`. Ex: `protected override ItemStorage CreatePasiTheMageStore(short number)`

### P: Posso redefinir um NPC completamente?
**R:** ❌ NÃO! Isso causa erro de duplicata. Use override para lojas e attributes apenas.

### P: Como adicionar novo NPC?
**R:** 
1. Verificar se número não existe
2. Definir em NpcInitialization.cs
3. Criar loja em MerchantStores.cs (se necessário)
4. Fazer spawn em Lorencia.cs

### P: Qual é a ordem de precedência de NPCs?
**R:** Version075 base → Version095d adiciona → VersionSeasonSix estende

---

## Última Atualização
- **Data:** 2026-01-12
- **Versão:** Season 6.3
- **Status:** ✅ Erro de duplicata corrigido
- **NPCs Ativos:** 13 (em Lorencia)
- **Lojas:** 7 (em Lorencia)

