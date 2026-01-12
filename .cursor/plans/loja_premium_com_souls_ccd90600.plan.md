---
name: Loja Premium com Souls
overview: Implementar uma loja premium acessivel via comando /premium e NPC, que aceita Jewel of Soul como moeda para comprar equipamentos de alta qualidade, wings e tickets de eventos.
todos:
  - id: premium-shop-command
    content: Criar PremiumShopChatCommandPlugIn.cs com /premium e /premium buy <id>
    status: pending
  - id: buy-premium-action
    content: Criar BuyPremiumItemAction.cs para processar compras com Jewel of Soul
    status: pending
  - id: premium-items-config
    content: Criar configuracao de itens premium em PremiumMerchantStore.cs
    status: pending
  - id: premium-npc
    content: Adicionar NPC Premium Merchant em NpcInitialization.cs
    status: pending
---

# Loja Premium com Jewel of Soul como Moeda

## Analise da Arquitetura Atual

O OpenMU possui um sistema robusto para lojas de NPCs baseado em:
- `MerchantStore` associado a `MonsterDefinition` para lojas de NPCs
- `TalkNpcAction` que exibe itens quando o jogador interage com um NPC
- Sistema de comandos de chat via plugins (`ChatCommandPlugInBase`)
- `ItemPriceCalculator` para calcular precos em Zen

**Desafio Principal:** O sistema atual so suporta Zen como moeda. Para usar Jewel of Soul, precisamos criar uma logica customizada de pagamento.

## Abordagem Recomendada

A implementacao mais limpa e adequada e criar:

1. **Comando de chat `/premium`** - Abre uma loja virtual que cobra Jewel of Soul
2. **NPC Premium Merchant** - Um NPC especial que usa a mesma loja
3. **Action customizada** - `BuyPremiumItemAction` que consome Jewels ao inves de Zen

## Arquitetura da Solucao

```mermaid
flowchart TD
    A[Player] -->|/premium| B[PremiumShopChatCommandPlugIn]
    A -->|Talk to NPC| C[TalkPremiumNpcAction]
    B --> D[OpenPremiumShop]
    C --> D
    D --> E[Show Premium Items]
    E --> F[Player selects item]
    F --> G[BuyPremiumItemAction]
    G --> H{Has enough Souls?}
    H -->|Yes| I[Remove Souls from Inventory]
    I --> J[Add Item to Inventory]
    H -->|No| K[Show error message]
```

## Arquivos a Criar/Modificar

### 1. Novo Plugin de Comando de Chat
[`src/GameLogic/PlugIns/ChatCommands/PremiumShopChatCommandPlugIn.cs`](src/GameLogic/PlugIns/ChatCommands/PremiumShopChatCommandPlugIn.cs) (novo)

### 2. Nova Action para Compra Premium
[`src/GameLogic/PlayerActions/Items/BuyPremiumItemAction.cs`](src/GameLogic/PlayerActions/Items/BuyPremiumItemAction.cs) (novo)

### 3. Definicao do NPC Premium
Modificar [`src/Persistence/Initialization/VersionSeasonSix/NpcInitialization.cs`](src/Persistence/Initialization/VersionSeasonSix/NpcInitialization.cs) para adicionar NPC "Premium Merchant"

### 4. Loja Premium com Itens
[`src/Persistence/Initialization/VersionSeasonSix/PremiumMerchantStore.cs`](src/Persistence/Initialization/VersionSeasonSix/PremiumMerchantStore.cs) (novo)

## Itens Sugeridos para Loja Premium

Baseado na jornada do jogador e para engajamento:

| Categoria | Item | Custo (Souls) | Fase do Jogador |
|-----------|------|---------------|-----------------|
| **Equipamento** | Dragon Set +5 | 3-5 Souls | Mid-game (L100-200) |
| **Equipamento** | Legendary Sword +7 | 5 Souls | Mid-game |
| **Wings** | Wings of Elf Lv1 | 10 Souls | Advanced (L200+) |
| **Wings** | Wings of Spirit Lv1 | 15 Souls | Advanced |
| **Tickets** | Blood Castle Ticket +3 | 1 Soul | Qualquer |
| **Tickets** | Devil Square Ticket +4 | 1 Soul | Qualquer |
| **Tickets** | Chaos Castle Ticket | 2 Souls | Mid-game |

## Implementacao Simplificada

Como o cliente MU nao suporta lojas com moeda alternativa nativamente, a abordagem mais pratica e:

1. Usar o comando `/premium` para listar itens disponiveis via chat
2. Comando `/premium buy <numero>` para comprar item especifico
3. Verificar Jewel of Soul no inventario e remover como pagamento
4. Adicionar item comprado ao inventario

Isso evita modificacoes complexas no protocolo cliente-servidor.

## Expansao Futura (Discord/Site)

A estrutura permite integracao futura com:
- API REST para consultar itens e saldo
- Webhook Discord para notificacoes
- Painel web para gerenciar loja premium
