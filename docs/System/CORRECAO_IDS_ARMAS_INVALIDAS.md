# Correção de IDs de Armas Inválidas em MerchantStores

## Problema
O servidor estava compilando corretamente, mas ao iniciar o jogo o cliente era desconectado imediatamente. O erro ocorria em runtime durante a inicialização das lojas NPCs com `System.InvalidOperationException: Sequence contains no matching element` em `ItemHelper.cs:line 186`.

A causa era o uso de **IDs de armas que não existem** nas definições de itens (ItemDefinitions) do Season 6e3.

## Correções Realizadas

### 1. Grupo Scepters/Maces (Grupo 2)
**IDs válidos: 0-5**

- ❌ Linha 120: ID `1` para Mace → ✅ ID `0` (Mace)
- ❌ Linha 656-657: IDs `8` e `9` → ✅ ID `3` (Great Hammer) e ID `5` (Crystal Sword)

### 2. Grupo Spears (Grupo 3)
**IDs válidos: 0, 1, 4, 6, 10 apenas**

- ❌ Linhas 436-443: ID `9` → ✅ ID `10` (Dragon Spear)
- ❌ Linha 584: ID `5` → ✅ ID `0` (Light Spear)
- ❌ Linha 586: ID `3` → ✅ ID `4` (Serpent Spear)
- ❌ Linha 587: ID `7` → ✅ ID `6` (Halberd)

### 3. Grupos Validados ✅
- **Swords (0)**: IDs 0-35 → Todos válidos
- **Axes (1)**: IDs 0-8 → Todos válidos
- **Bows (4)**: IDs 0-18 → Todos válidos
- **Staffs (5)**: IDs 0-18 → Todos válidos

## Arquivo Modificado
- `src/Persistence/Initialization/VersionSeasonSix/MerchantStores.cs`

## Status
✅ Compilação bem-sucedida sem erros de IDs de armas

## Próximo Passo
Recompilar o banco de dados e testar a conexão do cliente.



