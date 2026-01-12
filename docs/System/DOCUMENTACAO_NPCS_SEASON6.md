# Documentação de NPCs - Mu Online Season 6.3

## Hierarquia de Herança

```
Version075 (base)
    ↓
Version095d (herda de 075)
    ↓
VersionSeasonSix (herda de 095d)
```

**Importante:**

1. NPCs definidos em versões anteriores são herdados automaticamente
2. Não redefinir NPCs já existentes para evitar `ArgumentException: key already added`
3. NPCs spawnados em `base.CreateNpcSpawns()` já incluem os de Version075
4. Monsters spawnados em `base.CreateMonsterSpawns()` podem estar com áreas incorretas - sobrescrever se necessário

## NPCs Já Existentes em Version075 (NÃO adicionar novamente em Season 6)

| NPC ID  | Nome                  | Notas                                 |
| ------- | --------------------- | ------------------------------------- |
| 240     | Baz The Vault Keeper  | Já spawna em V075 (2x)                |
| 247     | Hanzo The Blacksmith  | Já spawna em V075                     |
| 248     | Wandering Merchant    | Já spawna em V075                     |
| 249     | Berdysh Guard         | Já spawna em V075 (5x)                |
| 250     | Wandering Merchant 02 | Já spawna em V075                     |
| 251     | Hanzo The Blacksmith  | Já spawna em V075                     |
| 253     | Isabella The Wizard   | Já spawna em V075                     |
| **254** | **Pasi The Mage**     | **Já spawna em V075 - NÃO DUPLICAR!** |
| **255** | **Lumen the Barmaid** | **Já spawna em V075 - NÃO DUPLICAR!** |

## NPCs de Merchant/Loja em Season 6

### NPCs Herdados de Version075 (Não redefina)

| NPC ID | Nome                    | Localização | Loja               | Tipo      |
| ------ | ----------------------- | ----------- | ------------------ | --------- |
| 240    | Baz The Vault Keeper    | Lorencia    | Vault Storage      | Merchant  |
| 241    | Guild Master            | Lorencia    | Guild Master       | Merchant  |
| 242    | Elf Lala                | Lorencia    | Items diversos     | Merchant  |
| 248    | Wandering Merchant (01) | Lorencia    | Items diversos     | Wandering |
| 249    | Berdysh Guard           | Lorencia    | Guard NPC          | Guard     |
| 250    | Wandering Merchant (02) | Lorencia    | Items diversos     | Wandering |
| 251    | Hanzo The Blacksmith    | Lorencia    | Armamentos/Shields | Merchant  |
| 253    | Isabella The Wizard     | Lorencia    | Scrolls mágicos    | Merchant  |
| 254    | **Pasi The Mage**       | Lorencia    | Scrolls iniciais   | Merchant  |
| 255    | **Lumen the Barmaid**   | Lorencia    | Poções/Bebidas     | Merchant  |

### NPCs Definidos em VersionSeasonSix

| NPC ID | Nome                      | Tipo                 | Loja                                     |
| ------ | ------------------------- | -------------------- | ---------------------------------------- |
| 226    | Pet Trainer               | PetTrainer           | N/A                                      |
| 229    | Marlon                    | Quest                | N/A                                      |
| 230    | Alex                      | Merchant             | Spear Weapons                            |
| 231    | Thompson the Merchant     | Merchant             | Potions                                  |
| 232    | Archangel                 | Statue               | N/A                                      |
| 233    | Messenger of Arch.        | BloodCastle          | N/A                                      |
| 256    | Lahap                     | Lahap                | N/A                                      |
| 257    | Elf Soldier               | Dialog               | N/A                                      |
| ...    | ...                       | ...                  | ...                                      |
| 375    | Chaos Card Master         | ChaosCardCombination | N/A                                      |
| 543    | Item Merchant             | Merchant             | Items                                    |
| 568    | Zyro (Wandering Merchant) | Merchant             | Items                                    |
| 669    | **Premium Master**        | Merchant             | Equipamentos +0 a +3, Consumíveis        |
| 670    | **Premium Free Master**   | Merchant             | Equipamentos +0 a +9 Excelente, Asas Lv1 |

## Lojas em Lorencia (Season 6)

### Spawn de NPCs (CreateNpcSpawns)

```csharp
// Spawn ID 16: Alex (NPC 230) - Spear Weapons
this.CreateMonsterSpawn(16, this.NpcDictionary[230], 62, 130, Direction.SouthEast);

// Spawn ID 17: Pasi The Mage (NPC 254) - Scrolls iniciais ⭐
this.CreateMonsterSpawn(17, this.NpcDictionary[254], 122, 110, Direction.SouthEast);

// Spawn ID 18: Baz The Vault Keeper (NPC 240) - Vault Storage
this.CreateMonsterSpawn(18, this.NpcDictionary[240], 96, 129, Direction.SouthWest);

// Spawn ID 19: Elf Lala (NPC 242) - Elf Equipment
this.CreateMonsterSpawn(19, this.NpcDictionary[242], 174, 129, Direction.SouthWest);

// Spawn ID 20: Berdysh Guard (NPC 249) - Guard (não vende)
this.CreateMonsterSpawn(20, this.NpcDictionary[249], 130, 128, Direction.SouthEast);

// Spawn ID 21: Lumen the Barmaid (NPC 255) - Potions ⭐
this.CreateMonsterSpawn(21, this.NpcDictionary[255], 132, 165, Direction.SouthEast);

// Spawn ID 22: Marlon (NPC 229) - Quest NPC (Wandering)
this.CreateMonsterSpawn(22, this.NpcDictionary[229], 136, 88, Direction.SouthWest, SpawnTrigger.Wandering);

// ... outros NPCs ...

// Spawn ID 27: Premium Master (NPC 669) - Premium Shop ⭐
this.CreateMonsterSpawn(27, this.NpcDictionary[669], 130, 145, Direction.SouthEast);

// Spawn ID 28: Premium Free Master (NPC 670) - Premium Free Shop ⭐
this.CreateMonsterSpawn(28, this.NpcDictionary[670], 135, 145, Direction.SouthEast);
```

## Items por Loja

### Pasi The Mage (NPC 254) - Scrolls Iniciais

```
- Scroll of Fire Ball
- Scroll of Power Wave
- Scroll of Lightning
- Scroll of Meteorite
- Scroll of Teleport
- Scroll of Ice
- Scroll of Poison
- Scroll of Evil Spirit
- Scroll of Hellfire
```

### Lumen the Barmaid (NPC 255) - Poções

```
- Ale x100
- Small Healing Potion x100
- Medium Healing Potion x100
- Large Healing Potion x100
- Small Mana Potion x100
- Medium Mana Potion x100
- Large Mana Potion x100
```

### Premium Master (NPC 669) - Equipamentos +0 a +3

```
✓ Consumíveis (100 cada):
  - Poções Small/Medium/Large
  - Mana Potions
  - Antídotos
  - Town Portal Scrolls

✓ Itens de Participação:
  - Scrolls de Arcanjo
  - Blood Bones
  - Devils Eyes & Keys
  - Scrolls de Evolução de Classe

✓ Equipamentos Progressivos (+0, +1, +2, +3):
  - Dark Wizard/Dark Lord: Dragon Set (Helm, Armor, Staff)
  - Dark Knight: Dragon Set (Helm, Armor, Double Blade)
  - Elf: Wind Set (Helm, Armor, Crossbow)

✓ Asas de Alto Nível (+15):
  - Wing of Storm
  - Wing of Eternal
  - Wing of Illusion
  - Wing of Ruin
  - Cape of Emperor
```

### Premium Free Master (NPC 670) - Equipamentos +0 a +9 Excelente

```
✓ Consumíveis (100 cada):
  - Mesmo padrão Premium
  - Items de evento (Satan, Angel, etc.)

✓ Asas Lv1 (TODAS 7 classes):
  - Wings of Elf Lv1
  - Wings of Heaven Lv1
  - Wings of Satan Lv1
  - Wings of Spirits Lv1
  - Wings of Soul Lv1
  - Wings of Dragon Lv1
  - Wings of Darkness Lv1

✓ Equipamentos Progressivos (+0, +3, +6 Excelent, +9 Excelent):
  - Dark Wizard/Dark Lord: Spirit Set
    * Helm: +0, +3, +6 Exc, +9 Exc
    * Armor: +0, +3, +6 Exc, +9 Exc
    * Staff: +0, +3, +6 Exc, +9 Exc

  - Dark Knight: Guardian Set
    * Helm: +0, +3, +6 Exc, +9 Exc
    * Armor: +0, +3, +6 Exc, +9 Exc
    * Axe: +0, +3, +6 Exc, +9 Exc

  - Elf: Silk Set
    * Helm: +0, +3, +6 Exc, +9 Exc
    * Armor: +0, +3, +6 Exc, +9 Exc
    * Crossbow: +0, +3, +6 Exc, +9 Exc
```

## Regras Importantes

### ✅ Fazer

- Referenciar NPCs herdados de versões anteriores (240-255 de Version075)
- Definir apenas NPCs novos de Season 6 (226, 229-233, 256-257, 375, 543, 568, 669, 670)
- Usar `NpcDictionary[npcId]` ao fazer spawn de NPCs
- Sempre adicionar comentário explicativo no spawn

### ❌ Não Fazer

- Redefinir NPCs que já existem em versões anteriores
- Usar números de NPC que conflitam com versões herdadas
- Fazer spawn de NPCs sem comentário
- Alterar definições de NPCs herdados na classe Season 6

## Método para Criar Nova Loja

1. **Adicionar método em MerchantStores.cs:**

```csharp
private ItemStorage CreateMyStoreStore(short number)
{
    List<Item> itemList = new ()
    {
        // Adicione itens aqui
    };
    var storage = this.CreateMerchantStore(itemList);
    storage.SetGuid(number);
    return storage;
}
```

2. **Definir NPC em NpcInitialization.cs (se for novo):**

```csharp
{
    var def = this.Context.CreateNew<MonsterDefinition>();
    def.Number = NOVO_ID;
    def.Designation = "Nome";
    def.NpcWindow = NpcWindow.Merchant;
    def.ObjectKind = NpcObjectKind.PassiveNpc;
    def.MerchantStore = this.CreateMyStoreStore((short)def.Number);
    this.GameConfiguration.Monsters.Add(def);
    def.SetGuid(def.Number);
}
```

3. **Fazer spawn em Maps/Lorencia.cs:**

```csharp
yield return this.CreateMonsterSpawn(SPAWN_ID, this.NpcDictionary[NOVO_ID], X, Y, Direction.SouthEast);
```

## Referência Rápida - NPCs de Lorencia (Season 6)

### NPCs Herdados de Version075 (base.CreateNpcSpawns)

| Spawn  | NPC     | Nome                      | Notas                   |
| ------ | ------- | ------------------------- | ----------------------- |
| 1      | 248     | Wandering Merchant        | V075                    |
| 2-3    | 240     | Baz The Vault Keeper (2x) | V075                    |
| 4-8    | 249     | Berdysh Guard (5x)        | V075                    |
| 9      | 247     | Hanzo The Blacksmith      | V075                    |
| 10     | 250     | Wandering Merchant 02     | V075                    |
| 11     | 251     | Hanzo The Blacksmith      | V075                    |
| 12     | 253     | Isabella The Wizard       | V075                    |
| **13** | **254** | **Pasi The Mage**         | **V075 - NÃO DUPLICAR** |
| **14** | **255** | **Lumen the Barmaid**     | **V075 - NÃO DUPLICAR** |

### NPCs Exclusivos de Season 6 (adicionados em Lorencia.cs)

| Spawn  | NPC     | Nome                         | Posição        | Tipo             |
| ------ | ------- | ---------------------------- | -------------- | ---------------- |
| 16     | 226     | Pet Trainer                  | (122, 110)     | Pet Training     |
| 17     | 230     | Alex                         | (62, 130)      | Spear Merchant   |
| 18     | 375     | Chaos Card Master            | (132, 161)     | Chaos            |
| 19     | 371     | Siege NPC                    | (130, 126)     | Siege            |
| 20     | 543     | Item Merchant                | (141, 143)     | Items            |
| 21     | 568     | Zyro (Wandering)             | (131, 139)     | Merchant         |
| **22** | **669** | **Premium Master** ⭐⭐      | **(127, 132)** | **Premium**      |
| **23** | **670** | **Premium Free Master** ⭐⭐ | **(133, 132)** | **Free Premium** |

---

## Monstros de Lorencia (Season 6)

**IMPORTANTE:** Season 6 sobrescreve `CreateMonsterSpawns()` para corrigir áreas de spawn.

| Spawn   | NPC | Nome               | Área (x1,x2,y1,y2) | Qtd |
| ------- | --- | ------------------ | ------------------ | --- |
| 120     | 000 | Bull Fighter       | (180,240,200,244)  | 45  |
| 121     | 003 | Spider             | (180,226,200,244)  | 45  |
| 122-123 | 002 | Budge Dragon       | (180,240,200,244)  | 60  |
| 124     | 006 | Lich               | (095,175,200,244)  | 20  |
| 125     | 014 | Skeleton Warrior   | (095,175,200,244)  | 15  |
| 126     | 001 | Hound              | (008,094,180,244)  | 45  |
| 127     | 004 | Elite Bull Fighter | (008,094,180,244)  | 45  |
| 128     | 007 | Giant              | (008,060,200,244)  | 15  |

**Área da cidade (safe zone):** aproximadamente (80-180, 80-180)
**Área de monstros:** Y >= 180 ou fora dos limites da cidade

---

## Changelog

### Season 6.3 - Build Atual

- ✅ Adicionado Premium Master (NPC 669) com equipamentos +0 a +3
- ✅ Adicionado Premium Free Master (NPC 670) com equipamentos +0 a +9 Excelente
- ✅ Removidas duplicatas de NPCs herdados (Pasi, Lumen, etc.)
- ✅ Corrigido spawn de monstros fora da cidade (antes spawnavam na cidade)
- ✅ Sobrescrito CreateMonsterSpawns() para áreas corretas
- ✅ Pet Trainer adicionado à cidade
