---
name: OpenMU Setup Simplificado
overview: Guia passo-a-passo simplificado para rodar o OpenMU localmente, focando em jogar rapidamente enquanto aprende a estrutura do codigo gradualmente.
todos:
  - id: install-dotnet
    content: Instalar .NET 10 SDK
    status: pending
  - id: install-postgres
    content: "Instalar PostgreSQL (senha: admin, porta: 5432)"
    status: pending
  - id: build-openmu
    content: Compilar OpenMU com dotnet build
    status: pending
  - id: start-server
    content: Iniciar servidor com -autostart -resolveIP:loopback
    status: pending
  - id: download-launcher
    content: Baixar e configurar OpenMU Launcher
    status: pending
  - id: play-game
    content: Conectar com conta test300/test300 e jogar!
    status: pending
  - id: explore-admin
    content: Explorar Admin Panel em http://localhost/
    status: pending
  - id: customize-rates
    content: Customizar taxas de XP/Drop no Admin Panel
    status: pending
---

# OpenMU - Guia Simplificado para Jogar HOJE

## Importante: O que voce NAO vai precisar

- SQL Server 2019 (OpenMU usa **PostgreSQL**, nao SQL Server)
- ODBC (nao e usado pelo OpenMU)
- Os MuServer files tradicionais (OpenMU e uma reescrita completa)

O SQL Server e ODBC que voce configurou seriam para os server files tradicionais. O OpenMU usa PostgreSQL, que e mais moderno e gratuito.---

## Arquitetura Simplificada

```mermaid
graph LR
    subgraph SeuPC [Seu Computador]
        Client[Cliente MU Season 6]
        Launcher[OpenMU Launcher]
        Server[OpenMU Server]
        Postgres[(PostgreSQL)]
        AdminPanel[Admin Panel Web]
    end
    
    Client --> Launcher
    Launcher --> Server
    Server --> Postgres
    AdminPanel --> Server
```

---

## PASSO 1: Instalar Dependencias (15-20 min)

### 1.1 Instalar .NET 10 SDK

**Download:** https://dotnet.microsoft.com/download/dotnet/10.0Ou via PowerShell (Admin):

```powershell
winget install Microsoft.DotNet.SDK.10
```

**Verificar instalacao:**

```powershell
dotnet --version
```

Deve mostrar algo como `10.0.xxx`

### 1.2 Instalar PostgreSQL

**Download:** https://www.postgresql.org/download/windows/Durante a instalacao:

1. Escolha a versao mais recente (16.x)
2. Selecione todos os componentes
3. Defina a senha do usuario `postgres` como: **`admin`** (importante!)
4. Mantenha a porta padrao: **5432**
5. Locale: deixe padrao

**Verificar instalacao:**

- Procure "pgAdmin" no Menu Iniciar
- Abra e conecte com senha `admin`

### 1.3 Instalar Node.js (opcional, mas recomendado)

**Download:** https://nodejs.org (versao LTS)Ou via PowerShell:

```powershell
winget install OpenJS.NodeJS.LTS
```

---

## PASSO 2: Compilar o OpenMU (10 min)

### 2.1 Abrir terminal no diretorio do OpenMU

```powershell
cd C:\Projects\workspace\OpenMU
```



### 2.2 Restaurar pacotes e compilar

```powershell
dotnet restore src/MUnique.OpenMU.sln
dotnet build src/MUnique.OpenMU.sln --configuration Release
```

Se aparecerem warnings, ignore. O importante e nao ter **errors**.---

## PASSO 3: Iniciar o Servidor (5 min)

### 3.1 Executar o servidor

```powershell
cd src/Startup
dotnet run --configuration Release -- -autostart -resolveIP:loopback
```

**O que esses parametros fazem:**

- `-autostart`: Inicia todos os servidores automaticamente
- `-resolveIP:loopback`: Usa IP local (127.127.127.127) para testes

### 3.2 Primeira execucao

Na primeira vez, o servidor vai:

1. Criar o banco de dados `openmu` no PostgreSQL
2. Criar todas as tabelas
3. Criar contas de teste automaticamente
4. Iniciar o Admin Panel na porta 80

**Aguarde ate ver:** `Admin panel is available at http://localhost/`

### 3.3 Acessar o Admin Panel

Abra o navegador e va para: **http://localhost/**Voce vera:

- 3 GameServers
- 1 ChatServer  
- 2 ConnectServers

Se nao iniciaram automaticamente, clique em "Start" em cada um.---

## PASSO 4: Configurar o Cliente (10 min)

### 4.1 Baixar o Launcher Oficial

**Download:** https://github.com/MUnique/OpenMU/releases/download/v0.9.0/MUnique.OpenMU.ClientLauncher_0.9.6.zip

1. Extraia o ZIP
2. Coloque na mesma pasta do seu cliente MU Season 6

### 4.2 Configurar o Launcher

1. Execute `MUnique.OpenMU.ClientLauncher.exe`
2. Configure:

- **Client Path:** Caminho para o `main.exe` do cliente
- **Server IP:** `127.127.127.127` (NAO use 127.0.0.1!)
- **Port:** `44405`

### 4.3 Iniciar o Jogo

Clique em "Launch" no Launcher.---

## PASSO 5: Jogar!

### Contas de Teste Pre-Criadas

| Usuario | Senha | Descricao ||---------|-------|-----------|| test0 | test0 | Level 1 || test300 | test300 | Level 300 || test400 | test400 | Level 400, Master || testgm | testgm | Game Master || ancient | ancient | Com sets antigos |

### Primeiros Passos no Jogo

1. Use `test300` / `test300` para comecar com um personagem forte
2. Explore Lorencia, Devias, Noria
3. Teste o sistema de combate

---

## Sobre Portas (Nao se preocupe!)

O OpenMU usa estas portas **automaticamente**:| Porta | Servico | Voce precisa fazer algo? ||-------|---------|--------------------------|| 80 | Admin Panel (web) | Nao, so acessar no navegador || 44405 | Connect Server | Nao, o launcher configura || 55901-55906 | Game Servers | Nao, automatico || 55980 | Chat Server | Nao, automatico || 5432 | PostgreSQL | Nao, ja instalado |**Se alguma porta estiver em uso:** O Windows mostrara um erro. Nesse caso, feche outros programas (Skype usa 80 as vezes) ou mude a porta no Admin Panel.---

## Troubleshooting Comum

### Erro: "Port 80 already in use"

```powershell
# Descobrir o que esta usando a porta 80
netstat -ano | findstr :80
# Matar o processo (substitua PID pelo numero)
taskkill /PID <PID> /F
```

Ou mude a porta do Admin Panel no arquivo [src/Startup/appsettings.json](src/Startup/appsettings.json).

### Erro: "Could not connect to PostgreSQL"

1. Verifique se PostgreSQL esta rodando (Services > postgresql-x64-16)
2. Verifique se a senha e `admin` em [src/Persistence/EntityFramework/ConnectionSettings.xml](src/Persistence/EntityFramework/ConnectionSettings.xml)

### Cliente desconecta ao selecionar servidor

- Use `-resolveIP:loopback` ao iniciar o servidor
- Ou mude no Admin Panel: Configuration > System > IP Resolver > Loopback

---

## Proximos Passos (Apos Jogar)

### Semana 1: Explorar

- Jogar com diferentes personagens
- Explorar o Admin Panel
- Entender a estrutura de pastas do codigo

### Semana 2: Customizar

- Modificar taxas de XP/Drop no Admin Panel
- Criar sua propria conta
- Explorar o codigo em [src/GameLogic/](src/GameLogic/)

### Semana 3: Desenvolver

- Fazer pequenas modificacoes no codigo
- Entender o sistema de plugins em [src/PlugIns/](src/PlugIns/)
- Integrar com Supabase para features externas

---

## Estrutura do Codigo (Para Referencia Futura)

```javascript
OpenMU/
├── src/
│   ├── Startup/           <- Ponto de entrada, onde voce executa
│   ├── GameLogic/         <- Logica do jogo (skills, combat, etc)
│   ├── GameServer/        <- Servidor de jogo
│   ├── ConnectServer/     <- Servidor de conexao
│   ├── Persistence/       <- Banco de dados
│   ├── Web/               <- Admin Panel (Blazor)
│   └── DataModel/         <- Modelos de dados
├── docs/                  <- Documentacao
└── deploy/                <- Docker configs










```