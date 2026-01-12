---
name: Automatizacao MuHelper Comandos
overview: Plano para implementar combate automatico (MuHelper), comandos de distribuicao de pontos, comandos informativos (ranking, eventos) e outras melhorias modernas no servidor OpenMU Season 6.
todos:
  - id: test-muhelper
    content: Testar MU Helper existente com cliente Season 6
    status: pending
  - id: cmd-stats
    content: Criar comando /stats para estatisticas do personagem
    status: pending
    dependencies:
      - test-muhelper
  - id: cmd-time
    content: Criar comando /time para horario do servidor
    status: pending
  - id: cmd-events
    content: Criar comando /events para proximos eventos agendados
    status: pending
    dependencies:
      - cmd-time
  - id: cmd-ranking
    content: Criar comando /ranking para top jogadores
    status: pending
    dependencies:
      - cmd-stats
  - id: enable-addcmds
    content: Habilitar comandos alternativos /addstr /addagi etc
    status: pending
---

# Automatizacao, Comandos e Melhorias Modernas para OpenMU

## Status Atual do Sistema

### 1. MU Helper (Combate Automatico) - JA IMPLEMENTADO

O OpenMU **ja possui** um sistema MU Helper funcional:**Arquivos principais:**

- [`src/GameLogic/MuHelper/MuHelper.cs`](src/GameLogic/MuHelper/MuHelper.cs) - Logica principal
- [`src/GameLogic/MuHelper/MuHelperConfiguration.cs`](src/GameLogic/MuHelper/MuHelperConfiguration.cs) - Configuracoes
- [`src/GameLogic/MuHelper/MuHelperFeaturePlugIn.cs`](src/GameLogic/MuHelper/MuHelperFeaturePlugIn.cs) - Plugin do sistema

**Como funciona:**

- Ativado pelo cliente (botao de Play/Pause no MU Helper do jogo)
- Cobra Zen do jogador a cada 5 minutos (configuravel)
- Nivel minimo: 1, maximo: 400 (configuravel)
- Sistema de estagios com custo crescente

**Acao necessaria:** Apenas configurar e testar. O cliente Season 6 ja deve ter a interface do MU Helper integrada.---

### 2. Comandos de Distribuicao de Pontos - JA IMPLEMENTADO

O OpenMU **ja possui** comandos para distribuir pontos:| Comando | Funcao | Status ||---------|--------|--------|| `/add str 100` | Adiciona 100 pontos de forca | Ativo || `/add agi 100` | Adiciona 100 pontos de agilidade | Ativo || `/add vit 100` | Adiciona 100 pontos de vitalidade | Ativo || `/add ene 100` | Adiciona 100 pontos de energia | Ativo || `/add cmd 100` | Adiciona 100 pontos de comando | Ativo |**Comandos alternativos (desabilitados por padrao):**

- `/addstr 100` - Adiciona forca diretamente
- `/addagi 100` - Adiciona agilidade diretamente
- Etc.

**Acao necessaria:** Habilitar os comandos alternativos via Admin Panel se desejar sintaxe mais curta.---

### 3. Comandos Informativos Existentes

| Comando | Funcao | Permissao ||---------|--------|-----------|| `/list` | Lista todos os comandos disponiveis | Normal || `/help <cmd>` | Mostra ajuda de um comando | Normal || `/online` | Mostra jogadores online | GM || `/reset` | Executa reset do personagem | Normal || `/post <msg>` | Envia mensagem global | Normal |---

## Funcionalidades a Implementar

### Fase 1: Comandos Informativos para Jogadores

| Comando | Funcao | Complexidade ||---------|--------|--------------|| `/stats` | Mostra estatisticas do personagem (nivel, resets, pontos) | Baixa || `/time` | Mostra horario do servidor | Baixa || `/events` | Mostra proximos eventos agendados | Media || `/ranking` | Mostra top 10 jogadores por nivel | Media || `/info <char>` | Mostra informacoes de outro jogador | Baixa |

### Fase 2: Comandos de Conveniencia

| Comando | Funcao | Complexidade ||---------|--------|--------------|| `/addall <tipo> <qtd>` | Adiciona todos os pontos em um atributo | Baixa || `/clearinv` | Limpa inventario (ja existe, verificar) | N/A || `/pk` | Ativa/desativa modo PK | Baixa || `/trade <player>` | Solicita troca com jogador | Media |

### Fase 3: Melhorias Modernas (Opcional)

| Funcionalidade | Descricao | Complexidade ||----------------|-----------|--------------|| Auto-Pickup | Coletar itens automaticamente | Alta || Quick Repair | Comando para reparar todos os itens | Media || Teleport Rapido | `/warp <mapa>` para jogadores normais | Baixa || Party Finder | Comando para encontrar party | Alta |---

## Arquitetura Tecnica

### Criar Novo Comando de Chat

Baseado em [`src/GameLogic/PlugIns/ChatCommands/ChatCommandPlugInBase.cs`](src/GameLogic/PlugIns/ChatCommands/ChatCommandPlugInBase.cs):

```csharp
[Guid("NOVO-GUID-AQUI")]
[PlugIn("Nome do comando", "Descricao")]
[ChatCommandHelp("/comando", "Descricao", typeof(Arguments))]
public class MeuComandoPlugIn : ChatCommandPlugInBase<MeuComandoArgs>, IChatCommandPlugIn
{
    private const string Command = "/comando";
    
    public override string Key => Command;
    public override CharacterStatus MinCharacterStatusRequirement => CharacterStatus.Normal;
    
    protected override async ValueTask DoHandleCommandAsync(Player player, MeuComandoArgs args)
    {
        // Logica do comando
        await this.ShowMessageToAsync(player, "Resultado").ConfigureAwait(false);
    }
}
```



### Sistema de Eventos Agendados

O OpenMU ja possui sistema de tarefas periodicas em [`src/GameLogic/PlugIns/PeriodicTasks/`](src/GameLogic/PlugIns/PeriodicTasks/):

- BloodCastleStartPlugIn
- DevilSquareStartPlugIn
- ChaosCastleStartPlugIn
- HappyHourPlugIn

Para comando `/events`, precisamos consultar as configuracoes desses plugins.---

## Recomendacao de Implementacao

### Prioridade 1 (Essencial)

1. Testar MU Helper existente com cliente Season 6
2. Criar comando `/stats` para ver estatisticas proprias
3. Criar comando `/time` para ver horario do servidor
4. Criar comando `/events` para ver proximos eventos

### Prioridade 2 (Qualidade de Vida)

5. Criar comando `/ranking` para ver top jogadores
6. Criar comando `/addall` para distribuir pontos rapidamente
7. Habilitar comandos `/addstr`, `/addagi`, etc.

### Prioridade 3 (Diferenciais)

8. Implementar Auto-Pickup (se cliente suportar)
9. Criar comando `/warp` para teleporte rapido
10. Sistema de anuncios automaticos de eventos

---

## Viabilidade Tecnica

| Funcionalidade | Viabilidade | Justificativa ||----------------|-------------|---------------|| MU Helper | PRONTO | Ja implementado no OpenMU || Comandos /add | PRONTO | Ja implementados || /stats, /time | FACIL | Apenas ler dados do Player || /events | MEDIA | Precisa acessar PeriodicTaskPlugIns || /ranking | MEDIA | Precisa query no banco de dados || Auto-Pickup | DIFICIL | Precisa modificar sistema de drops || Offline Mode | MUITO DIFICIL | Requer simulacao de jogador |---

## Proximos Passos

Antes de implementar, confirme: