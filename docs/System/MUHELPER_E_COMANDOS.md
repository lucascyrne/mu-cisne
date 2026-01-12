# Guia de Comandos - MU Online Server

## Guia Rápido do MU Helper

### O Que É?

O **MU Helper** é o sistema oficial de combate automático do MU Online. Permite que seu personagem ataque monstros automaticamente enquanto você faz outra coisa.

### Como Usar?

1. Pressione a tecla **`Z`** para abrir a janela do MU Helper
2. Configure:
   - **Range**: Distância de detecção de monstros (em tiles)
   - **Skill 1**: Habilidade principal de ataque
   - **Skill 2**: Habilidade secundária (opcional)
   - **HP/MP Potion**: Usar poções automaticamente
3. Pressione **`Home`** ou clique em **"PLAY"** para iniciar
4. Seu personagem atacará monstros na área automaticamente

### Custo

- Cobra **Zen a cada 5 minutos** (configurável)
- Valor aumenta de acordo com seu nível
- Custo aumenta com o tempo de uso (5 estágios)

### Dicas

- Funciona em qualquer mapa com monstros
- Use em áreas de farm (Tarkan, Devias, etc.)
- Configure auto-potion para não morrer
- Coleta de itens é automática

---

## Comandos de Chat

### Informação Pessoal

#### `/stats`

Mostra suas estatísticas de personagem.

**Uso:** `/stats`

**Resultado:**

```
=== Nome do Personagem ===
Nível: 120
Experiência: 1.234.567
Resets: 2
Pontos disponíveis: 15

=== Atributos ===
Força: 450
Agilidade: 400
Vitalidade: 500
Energia: 350
Comando: 100

=== Status ===
HP: 1500 / 1500
Mana: 800 / 800
Zen: 5.000.000
```

#### `/time`

Mostra a hora atual do servidor (UTC e hora local).

**Uso:** `/time`

**Resultado:** `Horário do Servidor - UTC: 2026-01-10 15:30:45 | Local: 12:30:45`

---

### Diversão e Informação

#### `/ranking`

Mostra o ranking dos 10 jogadores online com maior nível.

**Uso:** `/ranking`

**Resultado:**

```
=== Top 10 Jogadores Online ===
Pos | Nome                          | Nível
----+-------------------------------+-------
1   | Guerreiro                     | 450
2   | Mago                          | 420
3   | Arqueira                      | 400
...
```

#### `/events`

Mostra informações sobre eventos agendados.

**Uso:** `/events`

**Resultado:**

```
=== Eventos Agendados ===
Blood Castle: Verifique os horários no servidor
Devil Square: Verifique os horários no servidor
Chaos Castle: Verifique os horários no servidor
Happy Hour: Verifique os horários no servidor
```

---

### Distribuição de Pontos

#### `/add <tipo> <quantidade>`

Adiciona pontos em um atributo específico.

**Tipos:** `str` (força), `agi` (agilidade), `vit` (vitalidade), `ene` (energia), `cmd` (comando)

**Uso:** `/add str 100`

**Resultado:** Adiciona 100 pontos em força (se você tiver pontos disponíveis)

**Atalhos (se habilitados):**

- `/addstr 100` - Adiciona força
- `/addagi 100` - Adiciona agilidade
- `/addvit 100` - Adiciona vitalidade
- `/addene 100` - Adiciona energia
- `/addcmd 100` - Adiciona comando

---

### Gerenciamento de Inventário

#### `/organize`

Organiza seu inventário automaticamente, consolidando pilhas de itens iguais.

**Uso:** `/organize`

**Resultado:** `✓ Inventário organizado! 5 itens foram consolidados.`

**O que faz:**
- Agrupa itens iguais
- Consolida pilhas parciais em pilhas completas
- Libera espaço no inventário

---

### Gerenciamento Geral

#### `/list`

Lista todos os comandos disponíveis.

**Uso:** `/list`

#### `/help <comando>`

Mostra ajuda detalhada sobre um comando específico.

**Uso:** `/help stats`

#### `/reset`

Executa um reset do personagem (se disponível).

**Uso:** `/reset`

#### `/post <mensagem>`

Envia uma mensagem global para todos os jogadores.

**Uso:** `/post Olá galera! Alguém quer fazer party?`

---

## Comandos de GameMaster (GM)

#### `/online`

Mostra quantidade de GMs e jogadores online.

**Uso:** `/online`

**Resultado:** `[/online] 1 GM(s) and 5 player(s) online`

---

## Dicas e Truques

### Otimizar Farm

1. Abra MU Helper com **Z**
2. Configure skill de área (ex: Force Wave, Plasma Storm)
3. Ajuste Range para máximo (15+ tiles)
4. Ative auto HP/MP potion
5. Pressione **Home** para iniciar
6. Use `/stats` para monitorar ganho de XP

### Fazer Reset Eficiente

1. Distribua pontos com `/add` antes do reset
2. Use `/stats` para confirmar
3. Execute `/reset`
4. Novos pontos serão adicionados após reset

### Verificar Progresso

- `/stats` - Ver seu nível e pontos
- `/ranking` - Ver posição no ranking
- `/time` - Controlar tempo de farm

### Organizar Inventário

1. Use `/organize` para consolidar pilhas de itens
2. Libera espaço útil no inventário
3. Ideal antes de dropar novos itens
4. Funciona automaticamente com itens stackáveis

---

## Perguntas Frequentes

**P: Posso usar MU Helper em qualquer nível?**
R: Sim! MU Helper está disponível a partir do nível 1.

**P: Quanto custa usar MU Helper?**
R: O custo depende do seu nível e estágio. Começa baixo e aumenta com o tempo.

**P: Posso desativar MU Helper a qualquer momento?**
R: Sim! Pressione **Home** novamente ou clique em **"STOP"** na janela do MU Helper.

**P: O MU Helper coleta itens automaticamente?**
R: Sim, mas você pode configurar quais itens coletar na aba "Obtaining" do MU Helper.

**P: Qual o melhor lugar para farmar com MU Helper?**
R: Tarkan, Devias ou qualquer área com muitos monstros do seu nível.

---

## Suporte

Dúvidas ou problemas? Verifique:

- `/help <comando>` para ajuda de um comando específico
- `/list` para ver todos os comandos
- Admin Panel em `http://localhost/` para configurações avançadas
