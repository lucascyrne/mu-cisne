# 👑 Guia de Teste - Conta GM (Game Master)

## 🎯 Objetivo

Documentar como usar uma conta GM para testar funcionalidades **não disponíveis para jogadores normais**, como criação de itens, spawn de monstros, teleportação, e administração do servidor durante gameplay.

---

## 📋 Índice

1. [O que é uma Conta GM?](#o-que-é-uma-conta-gm)
2. [Criando uma Conta GM](#criando-uma-conta-gm)
3. [Acessando Admin Panel como GM](#acessando-admin-panel-como-gm)
4. [Comandos e Funções GM](#comandos-e-funções-gm)
5. [Testes com Amigos](#testes-com-amigos)
6. [Troubleshooting](#troubleshooting)

---

## O que é uma Conta GM?

### Definição

Uma **conta GM (Game Master)** é uma conta especial com permissões elevadas que permite:

- ✅ Criar itens do nada
- ✅ Dar itens a jogadores
- ✅ Teleportar-se e outros
- ✅ Spawn de monstros
- ✅ Modificar stats de jogadores
- ✅ Banir/unbanir contas
- ✅ Acessar Admin Panel integrado
- ✅ Ver logs de movimentação

### Diferenças: Jogador Normal vs GM

| Função | Jogador Normal | GM |
|--------|---|---|
| **Jogar normalmente** | ✅ Sim | ✅ Sim |
| **Criar itens** | ❌ Não | ✅ Sim (via command) |
| **Teleportar** | ❌ Não | ✅ Sim |
| **Ver estatísticas globais** | ❌ Não | ✅ Sim |
| **Modificar outro jogador** | ❌ Não | ✅ Sim |
| **Acessar Admin Panel** | ❌ Não | ✅ Sim |

---

## Criando uma Conta GM

### Passo 1: Criar Conta Normal

1. Acesse **Admin Panel:** `http://localhost/`
2. Vá para **Accounts** → **Create**
3. Preencha:
   - **Login Name:** `seu_nome_gm` (ex: `admin_teste`)
   - **Password:** senha forte
   - **E-Mail:** opcional
   - **State:** `Normal`
4. Clique **Create**

### Passo 2: Designar como GM (IMPORTANTE!)

⚠️ **Atualmente, OpenMU NÃO TEM sistema nativo de "rank GM".**

Porém, você pode usar a conta de **Admin Panel** para fazer operações de GM. Alternativas:

#### Opção A: Usar Admin Panel Diretamente (Recomendado)

A conta que criou no **Admin Panel** (`src/Web/AdminPanel/`) já tem acesso total.

**Credenciais padrão:**
- Username: `admin` (primeira conta criada)
- Password: a que você colocou

#### Opção B: Criar Sistema de GM Personalizado (Avançado)

Se você quer um sistema onde um jogador dentro do jogo possa usar comandos GM:

**Processo:**
1. Editar código em `src/GameLogic/` para adicionar sistema de comandos
2. Adicionar tabela de ranks no banco de dados
3. Compilar e reiniciar servidor

**Complexidade:** ⭐⭐⭐⭐ (Avançado)

---

## Acessando Admin Panel como GM

### Passo 1: Login no Admin Panel

```
URL: http://localhost/
```

Se rodando em outra máquina, substitua `localhost` pelo IP do servidor.

**Credenciais:**
- Username: `admin` (ou seu primeiro usuário criado)
- Password: sua senha

### Passo 2: Navegar pelas Seções

Uma vez logado, você tem acesso a:

#### 📊 Dashboard
- Visualizar jogadores online
- Ver estatísticas globais
- Monitorar saúde do servidor

#### 👥 Accounts
- Criar/editar/deletar contas
- Resetar senhas
- Mudar status de conta

#### 📦 Items
- Criar itens customizados
- Editar propriedades
- Atribuir a jogadores

#### 🗺️ Maps
- Criar/editar mapas
- Configurar spawns
- Ajustar dificuldade

#### ⚙️ Game Configuration
- Alterar rates globais
- Modificar drops
- Ajustar crafting

#### 🐛 Logs
- Ver histórico de logins
- Rastrear ações
- Auditar comportamento suspeito

---

## Comandos e Funções GM

### Via Admin Panel

#### 1. **Criar Item para Jogador**

```
1. Accounts → Selecione jogador
2. Edit Account
3. Characters → Selecione personagem
4. Inventory → Add Item
5. Escolha item, quantidade, nível, opções
6. Save
```

**Resultado:** Jogador recebe item na próxima vez que loga.

#### 2. **Modificar Stats de Jogador**

```
1. Accounts → Selecione jogador
2. Edit Account → Characters → Selecione personagem
3. Experience Points → Aumentar/diminuir XP
4. Strength/Dexterity/etc → Modificar stats
5. Save
```

**Resultado:** Mudanças refletem imediatamente (se jogador deslogar/logar).

#### 3. **Teleportar Jogador**

⚠️ OpenMU **NÃO TEM teleporte via admin diretamente**, mas você pode:
- Fazer jogador entrar em evento (teleporta automaticamente)
- Usar mapa especial de teste

#### 4. **Spawn de Monstros**

```
1. Maps → Selecione mapa
2. Monsters Spawns → Add
3. Escolha monstro
4. Configure quantidade e horário
5. Save
```

**Resultado:** Monstros aparecem no mapa automaticamente.

#### 5. **Ver Jogadores Online**

```
Dashboard → Online Players
Mostra:
- Nome do personagem
- Nível
- Localização (mapa)
- Tempo de sessão
- IP
```

#### 6. **Banir/Desbanir Jogador**

```
1. Accounts → Selecione conta
2. State → Mude para "Banned"
3. Save
```

**Resultado:** Jogador não consegue fazer login.

---

## Testes com Amigos

### Cenário 1: Teste de Economia

**O que fazer:**
1. Crie 2 contas de teste (2 amigos)
2. Dê itens raros a ambos via Admin Panel
3. Peça que façam trade entre si
4. Observe se sistema funciona

**O que avaliar:**
- ✅ Trade funciona?
- ✅ Itens são transferidos corretamente?
- ✅ Preços fazem sentido?

---

### Cenário 2: Teste de Combate PvP

**O que fazer:**
1. Crie 2 contas com mesma classe/nível
2. Dê equipamento idêntico via Admin Panel
3. Peça que façam PvP em arena
4. Observe dinâmica

**O que avaliar:**
- ✅ Combate é equilibrado?
- ✅ Skills funcionam corretamente?
- ✅ Dano está apropriado?

---

### Cenário 3: Teste de Evento

**O que fazer:**
1. Crie 3-4 contas de teste
2. Dê equipamento de mesmo nível
3. Peça que participem do Blood Castle
4. Observe dinâmica de grupo

**O que avaliar:**
- ✅ Evento começa normalmente?
- ✅ Monstros spawnam?
- ✅ Recompensas são distribuídas?
- ✅ Pontuação funciona?

---

### Cenário 4: Teste de Crafting

**O que fazer:**
1. Crie conta de teste
2. Dê itens e jewels via Admin Panel
3. Peça que tente upgrade +10
4. Teste sucesso e falha

**O que avaliar:**
- ✅ Crafting aceita items?
- ✅ Taxa de sucesso está correta?
- ✅ Resultado é apropriado?

---

### Cenário 5: Teste de Carga (Stress Test)

**O que fazer:**
1. Convide 5-10 amigos
2. Todos logam simultaneamente
3. Todos farmam em mapa diferente
4. Observe performance

**O que avaliar:**
- ✅ Servidor fica laggy?
- ✅ Desconexões acontecem?
- ✅ Performance degrada?
- ✅ Quanto tempo até falhar?

---

## Funções Úteis para Teste com Amigos

### Criar Itens Específicos via Admin

**Para testar novo equip:**
```
1. Items → Search "Sword of Archangel"
2. Selecione item
3. Create Instance
4. Dê a jogador
```

**Para testar diferentes níveis:**
```
1. Selecione item
2. Set Level: 1, 5, 10, 15
3. Crie instância para cada nível
4. Dê a diferentes jogadores
```

---

### Modificar Nível Rapidamente

**Para testar contéudo de fim de jogo:**
```
1. Account → Character
2. Set Experience = [Exp para L300]
3. Save
4. Jogador deslogar/logar
5. Personagem sobe para L300
```

**Valores úteis:**
- L1: 0
- L100: ~1 bilhão
- L200: ~100 bilhões
- L300: ~1 trilhão
- L400: ~10 trilhões

(Valores aproximados; cheque no banco de dados exato)

---

### Dar Múltiplos Itens

**Script para test completo:**
```
Para cada amigo:
1. Weapons → Espada Level 10
2. Armor Set → Completo Level 10
3. Jewels → 50x Bless, 20x Soul, 5x Chaos
4. Gold → 10.000.000
5. Potions → 100x HP, 100x Mana
```

**Resultado:** Amigos prontos para testar endgame imediatamente.

---

## Testes Recomendados com Amigos

### Fase 1: Basic Gameplay (1-2 horas)
- ✅ Criar contas
- ✅ Criar personagens
- ✅ Fazer login
- ✅ Mover-se e atacar monstros
- ✅ Usar skills
- ✅ Comprar/vender itens

**Feedback necessário:**
- Está divertido?
- Encontrou bugs?
- Performance OK?

---

### Fase 2: Intermediate Systems (2-3 horas)
- ✅ Trocas (trade)
- ✅ Party/grupo
- ✅ Crafting (chaos machine)
- ✅ Upgrade de itens

**Feedback necessário:**
- Trade funciona?
- Party lag?
- Crafting é justo?

---

### Fase 3: Advanced Features (2-3 horas)
- ✅ Events (Blood Castle)
- ✅ PvP em arena
- ✅ Duels
- ✅ Guild (se implementado)

**Feedback necessário:**
- Eventos são balanceados?
- PvP é divertido?
- Ranking funciona?

---

### Fase 4: Stress Test (30+ minutos)
- ✅ Todos logam simultaneamente
- ✅ Todos vão para mesmo mapa
- ✅ Todos atacam mesmo monstro
- ✅ Todos abrem chat/trade
- ✅ Observe por 30 minutos

**Métricas:**
- FPS mínimo mantido?
- Lag spikes?
- Crashes?
- Desconexões?

---

## Ferramentas de Debug

### Via Admin Panel

#### 1. **Ver Logs de Erro**
```
Dashboard → Logs/Errors
Mostra:
- Timestamp
- Tipo de erro
- Stack trace
- Jogador afetado
```

#### 2. **Monitor de Performance**
```
Dashboard → Performance
Mostra:
- CPU usage
- Memory usage
- Network bandwidth
- Jogadores online
- Taxa de ataque/segundo
```

#### 3. **Histórico de Transações**
```
Logs → Trade History
Mostra:
- Quem trocou o quê
- Quando
- Para quem
- Validação
```

---

## Troubleshooting

### Problema: Admin Panel não abre

**Solução:**
1. Verifique se servidor está rodando
2. Acesse `http://localhost/` (com barra final)
3. Se ainda não funciona, check porta 80 (antivírus pode bloquear)

### Problema: Não consegue logar no Admin Panel

**Solução:**
1. Verifique credenciais
2. Se esqueceu senha, edite banco de dados diretamente (avançado)
3. Crie nova conta de admin

### Problema: Item criado não aparece no inventário

**Solução:**
1. Verifique se item foi salvo
2. Peça jogador fazer logout e login
3. Check se quantidade estava > 0

### Problema: Modificação de stats não funciona

**Solução:**
1. Salve mudanças explicitamente
2. Peça jogador deslogar/logar
3. Verifique se valor está valid (não negativo)

### Problema: Evento não inicia quando solicitado

**Solução:**
1. Verifique se suficientes jogadores entraram
2. Check se level mínimo foi atingido
3. Verifique se há espaço no mapa
4. Recompile se alterou evento

---

## Checklist de Teste GM Completo

### Setup
- [ ] Conta Admin criada
- [ ] Admin Panel acessível
- [ ] Consegue logar no Admin
- [ ] Dashboard visível

### Gerenciamento de Conta
- [ ] Consegue criar conta de teste
- [ ] Consegue editar conta
- [ ] Consegue resetar senha
- [ ] Consegue banir conta

### Gerenciamento de Items
- [ ] Consegue criar item
- [ ] Consegue dar item a jogador
- [ ] Item aparece no inventário
- [ ] Múltiplos items funcionam

### Gerenciamento de Stats
- [ ] Consegue aumentar XP
- [ ] Consegue modificar força
- [ ] Mudanças refletem após login
- [ ] Stats persistem

### Teste com Amigos
- [ ] Amigos conseguem criar contas
- [ ] Amigos conseguem fazer login
- [ ] Amigos conseguem se comunicar
- [ ] Trade funciona entre amigos

### Teste de Evento
- [ ] Eventos podem ser configurados
- [ ] Eventos começam com jogadores
- [ ] Recompensas são dadas
- [ ] Stats são atualizados

---

## Próximos Passos

### Depois de completar testes básicos:

1. **Documentar Bugs**
   - Crie lista de issues encontradas
   - Registre exatamente como reproduzir
   - Priorize por severidade

2. **Feedback de Amigos**
   - Colete comentários por escrito
   - Pergunte: O que gostou? O que não?
   - Nota: Sugestões vs. Bugs

3. **Ajustar Conforme Necessário**
   - Fix bugs críticos primeira
   - Rebalance conforme feedback
   - Recompile e restart

4. **Próxima Rodada de Teste**
   - Com bugs fixos
   - Com rebalancing aplicado
   - Com mais amigos

---

## 🎓 Dicas de GM

### Boas Práticas

1. **Sempre Documente Testes**
   - Data
   - O que testou
   - Resultado
   - Bugs encontrados

2. **Não Dê Items Demais**
   - Pode quebrar economia
   - Use para teste específico
   - Limpe após teste

3. **Teste em Múltiplas Situações**
   - Sozinho
   - Com 1 amigo
   - Com grupo
   - Em stress test

4. **Comunique Mudanças**
   - Avise antes de modificar jogadores
   - Explique por que
   - Ofereça compensação se necessário

---

**Parabéns!** Você agora é um GM! 👑

Use este poder sabiamente para criar a melhor experiência possível para sua comunidade! 🎮

---

**Próximo passo:** Compartilhar servidor com amigos (veja `COMPARTILHAR_SERVIDOR.md`)

