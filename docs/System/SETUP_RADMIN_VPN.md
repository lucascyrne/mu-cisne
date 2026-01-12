# 🚀 Setup Rápido: Radmin VPN + MU Online

## 📋 Resumo

Você já tem uma rede Radmin VPN configurada. Este guia mostra como usar para MU Online.

---

## 🎯 Dados da Rede

```
Nome: MU CISNE
Senha: 123456
IP da Rede: 26.197.225.126
Porta do Servidor: 44405
```

---

## ⚡ Setup em 3 Passos

### Passo 1: Certifique-se que Radmin está Rodando

```
✅ Radmin VPN iniciado
✅ Conectado à rede "MU CISNE"
✅ IP da rede: 26.197.225.126 (confirmado)
```

### Passo 2: Inicie o Servidor OpenMU

```powershell
cd C:\Projects\workspace\OpenMU\src\Startup
dotnet run --configuration Release -- -autostart -resolveIP:loopback
```

**Verificar:**
- Admin Panel em `http://localhost/` (servidor rodando ✅)

### Passo 3: Comunique aos Amigos

Envie esta mensagem:

```
🎮 Servidor MU Online está online!

IP: 26.197.225.126:44405
Rede VPN: MU CISNE
Senha: 123456

Como conectar:
1. Inicie Radmin VPN
2. Entre na rede "MU CISNE" (senha: 123456)
3. Abra MU Client Launcher
4. Coloque IP: 26.197.225.126
5. Porta: 44405
6. Clique Launch!

Precisa de uma conta? Crie no Admin Panel:
http://localhost/
```

---

## 🔄 Fluxo Diário

**Para você (admin):**
```
1. Ligar PC / Iniciar Radmin VPN
2. Executar: dotnet run --configuration Release -- -autostart
3. Admin Panel pronto em http://localhost/
4. Amigos podem conectar via 26.197.225.126:44405
5. Gerenciar contas/itens/eventos no Admin Panel
6. Encerrar quando terminar
```

**Para amigos (players):**
```
1. Iniciar Radmin VPN
2. Entrar na rede "MU CISNE"
3. Abrir MU Client
4. Conectar em 26.197.225.126:44405
5. Jogar!
```

---

## ✅ Checklist

- [ ] Radmin VPN instalado e rodando
- [ ] Conectado à rede "MU CISNE"
- [ ] IP da rede confirmado: 26.197.225.126
- [ ] OpenMU servidor compilado
- [ ] Servidor rodando sem erros
- [ ] Admin Panel acessível
- [ ] Rates implementadas (100x XP, 0.5% drop)
- [ ] Amigos comunicados

---

## 🆘 Troubleshooting

### Problema: Amigo não consegue conectar

**Verificar:**
1. Amigo está na rede Radmin "MU CISNE"? (pedir screenshot)
2. IP correto? `26.197.225.126`
3. Porta correta? `44405`
4. Servidor está rodando? (verificar admin panel)

**Solução:**
- Amigo desconecta/reconecta Radmin
- Você reinicia servidor
- Tenta novamente

### Problema: "Server not found"

**Causas:**
1. Servidor não está rodando
2. IP errado na rede Radmin

**Solução:**
```powershell
# Verifique servidor
cd C:\Projects\workspace\OpenMU\src\Startup
dotnet run --configuration Release -- -autostart

# Verifique IP da rede no Radmin
# Deve ser: 26.197.225.126
```

### Problema: Muito lento/laggy

**Causas:**
1. Muitos jogadores simultâneos
2. Conexão de internet instável

**Solução:**
1. Limite a 5-10 amigos por sessão
2. Testa com menos conexões ativas
3. Reinicia Radmin se necessário

---

## 💡 Dicas

1. **Deixe Radmin sempre conectado**
   - Minimize na bandeja do sistema
   - Não fecha para economizar IP

2. **Reinicie servidor regularmente**
   - Se tiver problemas, kill processo e restart
   - Limpa memória e cache

3. **Backup de dados**
   - PostgreSQL database
   - Game files
   - Faça semanalmente

4. **Monitore Admin Panel**
   - Veja logs de erro
   - Verifique jogadores online
   - Anote bugs encontrados

---

## 🎮 Próximos Passos

1. **Hoje:** Teste com 1-2 amigos
2. **Semana 1:** Teste com grupo completo
3. **Semana 2:** Recolha feedback
4. **Semana 3:** Ajuste rates se necessário
5. **Futuro:** Expansão para mais amigos (VPN ou Cloud)

---

**Código:** Radmin VPN + OpenMU Season 6 = ✅ Pronto!

**Últimas alterações:**
- ✅ Rates implementadas (100.0f XP, 0.5% Jewels, +10% Crafting)
- ✅ Documentação de Radmin adicionada
- ✅ Guia simplificado criado

**Status:** 🟢 Pronto para jogar com amigos!

---

*Data: January 2025*
*Versão: 1.0*
*Setup: Radmin VPN + MU Online Season 6*

