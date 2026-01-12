# Correção: Monstros Spawnando Dentro da Cidade de Lorencia

## Problema Identificado

Monstros (Bull Fighter, Spider, etc.) estavam aparecendo dentro da cidade de Lorencia, causando gameplay impossível.

## Causa Raiz

O método `CreateMonsterSpawns()` foi adicionado incorretamente em `VersionSeasonSix/Maps/Lorencia.cs`, sobrescrevendo a classe base com coordenadas erradas:

```csharp
// ERRADO - Coordenadas Y=200-244 ficam dentro da cidade
yield return this.CreateMonsterSpawn(120, this.NpcDictionary[000], 180, 240, 200, 244, 45);
```

## Solução Aplicada

Removido completamente o método `CreateMonsterSpawns()` de `VersionSeasonSix/Maps/Lorencia.cs` para herdar o comportamento correto da classe base `Version075.Maps.Lorencia`:

```csharp
// CORRETO - Coordenadas X=135-240, Y=020-088 (área sul fora da cidade)
yield return this.CreateMonsterSpawn(120, this.NpcDictionary[000], 135, 240, 020, 088, 45);
```

## Coordenadas Corretas por Monstro

| Monstro | ID | X1-X2 | Y1-Y2 | Localização |
|---------|-----|-------|-------|-------------|
| Bull Fighter | 120 | 135-240 | 020-088 | Área sul fora da cidade |
| Spider | 121 | 180-226 | 090-244 | Campos leste |
| Budge Dragon | 122-123 | 180-226/135-240 | 090-244/020-088 | Campos e sul |
| Lich | 124 | 095-175 | 168-244 | Campos norte |
| Skeleton Warrior | 125 | 095-175 | 168-244 | Campos norte |
| Hound | 126 | 008-094 | 011-244 | Campos oeste |
| Elite Bull Fighter | 127 | 008-094 | 011-244 | Campos oeste |
| Giant | 128 | 008-060 | 011-080 | Canto noroeste |

## NPCs em Lorencia (Não Afetados)

Os seguintes NPCs continuam funcionando normalmente:
- NPC 255: Lumen the Barmaid (Bar - centro)
- NPC 254: Pasi the Mage
- NPC 242: Elf Lala
- NPC 247: Hanzo the Blacksmith
- NPC 669: Premium Master
- NPC 670: Premium Free Master
- NPC 568: Wandering Merchant Zyro

## Status

✅ **CORRIGIDO** - Monstros não aparecem mais dentro da cidade.

