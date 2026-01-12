# 🧪 Guia de Testes - Servidor OpenMU

Documentação completa para testar o servidor OpenMU com as contas de teste pré-criadas.

---

## 📋 Índice Rápido

1. [Status do Servidor](#status-do-servidor)
2. [Contas de Teste](#contas-de-teste)
3. [Prioridade 1: Testes Básicos](#prioridade-1-testes-básicos)
4. [Prioridade 2: Testes de Gameplay](#prioridade-2-testes-de-gameplay)
5. [Prioridade 3: Testes Avançados](#prioridade-3-testes-avançados)
6. [Verificações no Banco de Dados](#verificações-no-banco-de-dados)
7. [Troubleshooting](#troubleshooting)

---

## Status do Servidor

### ✅ Verificar se o Servidor Está Rodando

**PowerShell:**

```powershell
# Ver processos .NET rodando
Get-Process | Where-Object {$_.ProcessName -like "*dotnet*"}

# Ou verifique se as portas estão ativas
netstat -ano | findstr "80 5432 44405 55901"
```

**Esperado:**

- ✅ Porta 80: Admin Panel
- ✅ Porta 5432: PostgreSQL
- ✅ Porta 44405: Connect Server
- ✅ Porta 55901-55906: Game Servers

### 🌐 Acessar Admin Panel

```
http://localhost/
```

**Você deve ver:**

- ✅ Dashboard com status dos servidores
- ✅ 3 GameServers (todos "Started")
- ✅ 1 ChatServer (rodando)
- ✅ 2 ConnectServers (rodando)

---

## Contas de Teste

| Usuário     | Senha   | Nível | Classe   | Propósito           |
| ----------- | ------- | ----- | -------- | ------------------- |
| **test300** | test300 | 300   | Diversas | ⭐ **Comecar aqui** |
| test400     | test400 | 400   | Master   | Testes avançados    |
| test0       | test0   | 1     | Diversas | Testes iniciante    |
| testgm      | testgm  | 300+  | Diversas | Game Master (admin) |
| ancient     | ancient | 330   | Diversas | Com sets antigos    |
| socket      | socket  | 380   | Diversas | Com socket items    |

---

# 🎯 PRIORIDADE 1: Testes Básicos

**Tempo estimado: 15 minutos**

## 1.1 Conexão ao Servidor

### Setup Launcher

1. Baixe: https://github.com/MUnique/OpenMU/releases/download/v0.9.0/MUnique.OpenMU.ClientLauncher_0.9.6.zip
2. Extraia na pasta do cliente MU Season 6
3. Execute `MUnique.OpenMU.ClientLauncher.exe`
4. Configure:
   - **Client Path:** Seu `main.exe` Season 6
   - **Server IP:** `127.127.127.127` (⚠️ **NÃO 127.0.0.1**)
   - **Port:** `44405`
5. Clique **"Launch"**

### Teste de Login

**Objetivo:** Conectar e fazer login com sucesso

| Passo | Ação                          | Resultado Esperado               |
| ----- | ----------------------------- | -------------------------------- |
| 1     | Launcher inicia cliente       | Cliente abre normalmente         |
| 2     | Inserir `test300` / `test300` | Login aceito                     |
| 3     | Aguardar carregamento         | Game loaded com sucesso          |
| 4     | Ver personagens               | Deve aparecer vários personagens |
| 5     | Selecionar personagem         | Entra no jogo                    |

**Se falhar:**

- Verificar IP Resolver: `http://localhost/` > Configuration > System > Loopback
- Verificar se ConnectServers estão "Started"

---

## 1.2 Navegação Básica

**Objetivo:** Testar controles e interface

| Teste             | Atalho/Ação | Esperado                      |
| ----------------- | ----------- | ----------------------------- |
| Abrir Inventário  | I           | Inventário abre               |
| Abrir Habilidades | S           | Tela de skills aparece        |
| Abrir Quests      | Q           | Quests aparecem (se houver)   |
| Abrir Mapa        | M           | Minimapa funciona             |
| Chat              | Enter       | Digitar e enviar mensagem     |
| Mover personagem  | Setas/WASD  | Personagem se move suavemente |

---

## 1.3 Verificação de Dados

**Objetivo:** Confirmar que o banco de dados foi populado corretamente

**No DBeaver (conectado ao banco `openmu`):**

```sql
-- Ver se a conta test300 existe
SELECT account_id, login_name FROM account.account
WHERE login_name = 'test300';

-- Contar total de contas
SELECT COUNT(*) FROM account.account;

-- Ver personagens de test300
SELECT character_id, character_name, level FROM character.character
WHERE account_id = (SELECT account_id FROM account.account WHERE login_name = 'test300');
```

**Resultado esperado:**

- ✅ Encontrar conta test300
- ✅ Encontrar vários personagens
- ✅ Total de contas >= 10 (todas as contas de teste)

---

# 🎮 PRIORIDADE 2: Testes de Gameplay

**Tempo estimado: 30 minutos**

## 2.1 Combate Básico

**Objetivo:** Testar sistema de combate

| Teste             | Ação                              | Resultado Esperado       |
| ----------------- | --------------------------------- | ------------------------ |
| **Ataque melee**  | Clicar em monstro + A             | Dano e animação aparecem |
| **Spell mágica**  | Selecionar skill > clicar inimigo | Spell é lançada          |
| **Dano recebido** | Tomar dano                        | Health bar decresce      |
| **Loot**          | Matar monstro                     | Item cai no chão         |
| **Pick up**       | Clicar em item                    | Item vai ao inventário   |

**Monstros recomendados para testar:**

- Lorencia: Bugs, Deer (fáceis)
- Devias: Imps, Monsters (médios)

---

## 2.2 Inventário e Items

**Objetivo:** Testar gerenciamento de items

| Teste                | Ação                  | Resultado Esperado    |
| -------------------- | --------------------- | --------------------- |
| **Abrir inventário** | I                     | Grid de items aparece |
| **Equipar item**     | Arrastar para slot    | Item equipa           |
| **Unequip**          | Arrastar para invent. | Item desequipa        |
| **Drop item**        | Shift + Click         | Item cai no chão      |
| **Limpar invent.**   | Vender items          | Espaço libera         |

---

## 2.3 Experiência e Leveling

**Objetivo:** Confirmar ganho de XP

| Teste                | Ação              | Verificação                         |
| -------------------- | ----------------- | ----------------------------------- |
| **Matando monstros** | Matar 10 monstros | XP aumenta na tela                  |
| **Level up**         | Continuar matando | Quando level sobe, mensagem aparece |
| **Stats aumentam**   | Level up          | ATK, DEF aumentam                   |

**No DBeaver (durante o teste):**

```sql
-- Ver XP do personagem
SELECT character_name, level, experience FROM character.character
WHERE character_name LIKE 'test300%' LIMIT 1;
```

---

## 2.4 Chat e Social

**Objetivo:** Testar comunicação

| Teste               | Ação                   | Resultado                      |
| ------------------- | ---------------------- | ------------------------------ |
| **Chat global**     | Digitar mensagem       | Aparece para outros            |
| **Whisper privado** | /whisper nome mensagem | Aparece para alvo              |
| **Guild chat**      | /guild mensagem        | Aparece para guild (se houver) |

---

# 🔬 PRIORIDADE 3: Testes Avançados

**Tempo estimado: 1 hora**

## 3.1 Contas Especiais

### Testando testgm (Game Master)

**Objetivo:** Verificar permissões de admin

```
Login: testgm
Senha: testgm
```

**Esperado:**

- ✅ Comando @level ou /level funciona
- ✅ Pode teletransportar (@go ou /move)
- ✅ Pode invisível (@invisible)
- ✅ Acesso a comandos admin

---

## 3.2 Múltiplas Contas Simultâneas

**Objetivo:** Testar servidor sob múltiplas conexões

| Teste              | Ação                | Resultado           |
| ------------------ | ------------------- | ------------------- |
| **2 personagens**  | Abrir 2 launchers   | Ambas conectam      |
| **Interação**      | Personagens perto   | Um pode ver o outro |
| **PvP (se ativo)** | Atacar outro player | Dano é mútuo        |

---

## 3.3 Persistência de Dados

**Objetivo:** Confirmar que dados são salvos

**Procedimento:**

1. Conecte com `test300`
2. Mate monstros (ganhe XP)
3. Desconecte (logout)
4. Conecte novamente
5. Verifique: XP ainda está lá?

**No DBeaver:**

```sql
-- Antes e depois de sair
SELECT character_name, level, experience, money
FROM character.character
WHERE character_name LIKE 'test300%' LIMIT 1;
```

---

## 3.4 Admin Panel Interativo

**Objetivo:** Testar customização via web

### Acessar Admin Panel

```
http://localhost/
```

### Testes a Fazer

| Feature           | Onde                         | O que testar                  |
| ----------------- | ---------------------------- | ----------------------------- |
| **Rates**         | Configuration > Server Rates | Aumentar XP de 100% para 200% |
| **Drop Rates**    | Configuration > Drop Rates   | Aumentar chance de drop       |
| **Server Status** | Dashboard                    | Ver players online            |
| **Item Editor**   | (se disponível)              | Visualizar itens              |

**Verificar efeito:**

```
1. Mudança no admin
2. Matar monstro
3. XP deve aumentar 2x
```

---

## 3.5 Resets (Resets de Personagem)

**Objetivo:** Testar sistema de resets

**Objetivo final:**

- Personagem com múltiplos resets e grand resets
- Verificar se afeta stats corretamente

---

# 🗄️ Verificações no Banco de Dados

Todos os testes devem ser validados no **DBeaver** (conectado a banco `openmu`).

## Conectar ao Banco de Dados

1. DBeaver > Edit Connection > Database: `openmu`
2. Test Connection > Finish

## Queries Essenciais

### 1. Verificar Accounts

```sql
SELECT account_id, login_name, creation_date
FROM account.account
ORDER BY account_id
LIMIT 10;
```

**Esperado:** 10+ contas (test0, test300, test400, testgm, etc.)

---

### 2. Verificar Personagens

```sql
SELECT character_id, character_name, character_class, level, experience
FROM character.character
ORDER BY character_id
LIMIT 20;
```

**Esperado:** 20+ personagens em vários níveis

---

### 3. Ver XP de um Personagem Específico

```sql
SELECT character_name, level, experience, money
FROM character.character
WHERE character_name LIKE 'test300%'
LIMIT 1;
```

---

### 4. Ver Inventário de um Personagem

```sql
SELECT
    it.item_slot,
    id.name as item_name,
    it.level,
    it.durability,
    it.enhancement
FROM character.item it
JOIN data.item_definition id ON it.item_definition_id = id.number
WHERE it.character_id = (
    SELECT character_id FROM character.character
    WHERE character_name LIKE 'test300%' LIMIT 1
)
ORDER BY it.item_slot;
```

---

### 5. Ver Skills de um Personagem

```sql
SELECT
    se.skill_id,
    se.level as skill_level,
    s.name
FROM character.skill_entry se
JOIN data.skill s ON se.skill_id = s.skill_id
WHERE se.character_id = (
    SELECT character_id FROM character.character
    WHERE character_name LIKE 'test300%' LIMIT 1
)
ORDER BY se.skill_id;
```

---

### 6. Modificar XP/Level (Teste de Persistência)

```sql
-- ANTES do teste
SELECT character_name, level, experience
FROM character.character
WHERE character_name LIKE 'test300%' LIMIT 1;

-- Aumentar level
UPDATE character.character
SET level = 350, experience = 0
WHERE character_name LIKE 'test300%';

-- Verificar ingame se mudou
-- Se sim, dados são persistentes ✅
```

---

# 🐛 Troubleshooting

## Problema: Não Consegue Conectar ao Servidor

**Checklist:**

```
☐ Servidor OpenMU está rodando? (PowerShell com dotnet run)
☐ PostgreSQL está rodando? (Get-Service postgresql-16)
☐ ConnectServers estão "Started"? (http://localhost/)
☐ Usando IP 127.127.127.127 (não 127.0.0.1)?
☐ Porta 44405 está aberta? (netstat -ano | findstr 44405)
```

**Solução:**

1. Reinicie o servidor OpenMU
2. Aguarde 2-3 minutos
3. Verifique Admin Panel: `http://localhost/`

---

## Problema: Personagem Não Aparece

**Checklist:**

```
☐ Conta login_name correto?
☐ Personagens existem no banco? (SQL query acima)
☐ Cache do cliente? (Feche e reabra launcher)
```

**SQL para verificar:**

```sql
SELECT * FROM character.character
WHERE account_id = (SELECT account_id FROM account.account
WHERE login_name = 'test300');
```

---

## Problema: Dano não aparece

**Checklist:**

```
☐ Personagem tem equipamento?
☐ Habilidades estão aprendidas?
☐ Monstro não é imune?
```

**Ver stats do personagem:**

```sql
SELECT character_name, level, experience, stat_points
FROM character.character
WHERE character_name LIKE 'test300%' LIMIT 1;
```

---

## Problema: Dados não são salvos (XP desaparece)

**Verificar:**

1. Feche o cliente normalmente (logout)
2. Aguarde 5 segundos
3. Reconecte

**Se ainda não funcionar:**

```sql
-- Ver logs de updates
SELECT * FROM character.character
WHERE character_name LIKE 'test300%' LIMIT 1;

-- Forçar update manual
UPDATE character.character
SET experience = 1000000
WHERE character_name LIKE 'test300%';
```

---

# 📝 Relatório de Testes

Use este template para documentar seus testes:

```
Data: 2026-01-XX
Tester: [Seu nome]

PRIORIDADE 1: BÁSICO
- [ ] Login com test300: PASSAR/FALHAR
- [ ] Navegação: PASSAR/FALHAR
- [ ] Banco de dados verificado: PASSAR/FALHAR

PRIORIDADE 2: GAMEPLAY
- [ ] Combate funciona: PASSAR/FALHAR
- [ ] Items funcionam: PASSAR/FALHAR
- [ ] XP aumenta: PASSAR/FALHAR
- [ ] Chat funciona: PASSAR/FALHAR

PRIORIDADE 3: AVANÇADO
- [ ] Admin Panel: PASSAR/FALHAR
- [ ] Múltiplos players: PASSAR/FALHAR
- [ ] Persistência: PASSAR/FALHAR

BUGS ENCONTRADOS:
1. [Descrição]
2. [Descrição]

OBSERVAÇÕES:
```

---

## 🚀 Próximos Passos

Após completar todos os testes:

1. **Documentar resultados** em um arquivo `TEST_RESULTS.md`
2. **Criar issues** para cada bug encontrado
3. **Explorar código** em `src/GameLogic/` para entender lógica
4. **Começar customizações** (taxas, items, etc.)
5. **Integrar Supabase** para features externas

---

**Dúvidas? Procure pelas seções acima ou consulte o Admin Panel em http://localhost/**
