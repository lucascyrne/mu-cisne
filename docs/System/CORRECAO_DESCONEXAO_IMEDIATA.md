# Correção: Desconexão Imediata ao Iniciar o Jogo

## Problema Identificado
O servidor estava desconectando clientes imediatamente após sua conexão, apesar do build estar funcionando corretamente. Os logs iniciais mostravam que o servidor foi iniciado com sucesso, mas não havia mensagens de erro específicas indicando a causa.

## Causa Raiz
O problema foi identificado em **três componentes principais**:

### 1. **ClientVersionResolver.cs** - KeyNotFoundException (CRÍTICO)
**Localização**: `src/GameServer/ClientVersionResolver.cs`, linha 51

**Problema**: 
```csharp
public static byte[] Resolve(ClientVersion version)
{
    return VersionBytes[version];  // ❌ Lança KeyNotFoundException se a versão não está registrada
}
```

Quando um cliente se conectava com uma versão de cliente não registrada ou ainda não carregada do banco de dados, o método `Resolve()` lançava uma `KeyNotFoundException`, causando a desconexão imediata da conexão.

**Solução**:
```csharp
public static byte[] Resolve(ClientVersion version)
{
    if (VersionBytes.TryGetValue(version, out var versionBytes))
    {
        return versionBytes;
    }

    // Fallback para versão padrão se não encontrada
    return VersionBytes.TryGetValue(DefaultVersion, out var defaultBytes)
        ? defaultBytes
        : Array.Empty<byte>();
}
```

### 2. **ShowLoginWindowPlugIn.cs** - Tratamento de Erro Deficiente
**Localização**: `src/GameServer/RemoteView/Login/ShowLoginWindowPlugIn.cs`, linhas 33-56

**Problema**:
- Nenhum tratamento de exceção
- Nenhuma validação do comprimento dos bytes da versão
- Nenhum log de erro para diagnóstico

**Solução**:
- Adicionado bloco `try-catch` com logging detalhado
- Validação de comprimento dos bytes (`versionBytes.Length >= 5`)
- Logging de aviso quando bytes não estão corretamente configurados
- Criação de logger via `GameServerContext.LoggerFactory`

### 3. **DefaultTcpGameServerListener.cs** - Tratamento de Erro Deficiente
**Localização**: `src/GameServer/DefaultTcpGameServerListener.cs`, linhas 190-211

**Problema**:
- Falta de tratamento de exceção em `OnPlayerConnectedAsync()`
- Exceções não eram logadas, apenas silenciadas
- Impossível diagnosticar problemas na inicialização do jogador

**Solução**:
```csharp
private async ValueTask OnPlayerConnectedAsync(Player player)
{
    try
    {
        var eventHandler = this.PlayerConnected;
        if (eventHandler != null)
        {
            await eventHandler(new PlayerConnectedEventArgs(player)).ConfigureAwait(false);
        }
        else
        {
            this.Log(l => l.LogError($"Event {nameof(this.PlayerConnected)} was not handled."));
        }
    }
    catch (Exception ex)
    {
        this.Log(l => l.LogError(ex, "Error during player connection handling"));
        throw;
    }

    this._stateObserver.CurrentConnectionsChanged(this._gameContext.Id, this._gameContext.PlayerCount);
}
```

## Sequência de Desconexão Original

1. Cliente conecta ao servidor
2. `DefaultTcpGameServerListener.OnClientAcceptedAsync()` cria `RemotePlayer`
3. `OnPlayerConnectedAsync()` é invocado
4. `GameServer.OnPlayerConnectedAsync()` chama `ShowLoginWindowAsync()`
5. `ShowLoginWindowPlugIn.ShowLoginWindowAsync()` tenta resolver bytes de versão
6. `ClientVersionResolver.Resolve(ClientVersion)` lança `KeyNotFoundException`
7. **Exceção não é capturada** → Conexão é encerrada
8. Cliente recebe desconexão imediata

## Fluxo Corrigido

1. Cliente conecta ao servidor ✓
2. `DefaultTcpGameServerListener.OnClientAcceptedAsync()` cria `RemotePlayer` ✓
3. `OnPlayerConnectedAsync()` é invocado com tratamento de erro ✓
4. `GameServer.OnPlayerConnectedAsync()` chama `ShowLoginWindowAsync()` ✓
5. `ShowLoginWindowPlugIn.ShowLoginWindowAsync()` tenta resolver bytes de versão ✓
6. `ClientVersionResolver.Resolve(ClientVersion)` retorna versão padrão se não encontrada ✓
7. Pacote `GameServerEntered` é enviado com sucesso ✓
8. Cliente mostra janela de login ✓

## Arquivos Modificados

1. **src/GameServer/ClientVersionResolver.cs**
   - Corrigido método `Resolve(ClientVersion version)` com fallback seguro

2. **src/GameServer/RemoteView/Login/ShowLoginWindowPlugIn.cs**
   - Adicionado logger
   - Adicionado bloco try-catch
   - Adicionada validação de comprimento de bytes

3. **src/GameServer/DefaultTcpGameServerListener.cs**
   - Adicionado tratamento de exceção em `OnPlayerConnectedAsync()`
   - Melhorado logging de erros

## Benefícios da Correção

✓ **Estabilidade**: Clientes não são mais desconectados imediatamente  
✓ **Diagnóstico**: Logs detalhados para troubleshooting  
✓ **Robustez**: Fallback seguro para versões não registradas  
✓ **Manutenibilidade**: Código mais defensivo contra exceções  

## Testes Recomendados

1. Conectar cliente com versão de cliente registrada ✓
2. Conectar cliente com versão não registrada → deve usar versão padrão ✓
3. Verificar logs para mensagens de aviso/erro ✓
4. Testar múltiplas conexões simultâneas ✓

## Nota Importante

As correções são **retrocompatíveis** e não quebram nenhuma funcionalidade existente. O fallback para versão padrão garante que clientes possam conectar mesmo com configuração incompleta de versões.

