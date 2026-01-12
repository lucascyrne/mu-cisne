# 🔧 Instruções para Recriar o Banco de Dados

## ⚠️ Problema Identificado

Ao tentar conectar ao jogo, há desconexão com mensagem "You are disconnected from the server".

**Causa:** A inicialização do novo NPC #350 "Premium Master" requer que o banco de dados seja recriado para sincronizar as mudanças de configuração.

## ✅ Solução Implementada

Foi corrigido o problema de **conflito de slot numbers** na Premium Shop:
- ✅ Os slots agora são sequenciais (0-9) em vez de reutilizar slots de outras lojas
- ✅ O NPC #350 agora será inicializado corretamente
- ✅ A loja premium terá todos os scrolls de classe

## 🔄 Como Recriar o Banco de Dados

### Opção 1: Deletar Arquivo do BD (Recomendado para Desenvolvimento)

1. **Localize o arquivo do banco de dados:**
   ```
   Procure por arquivos com extensão .db ou .sqlite em:
   - C:\Projects\workspace\OpenMU\data\
   - C:\Projects\workspace\OpenMU\bin\Release\
   - Ou onde seu projeto está armazenando o BD
   ```

2. **Delete o arquivo do BD:**
   ```
   Feche o Visual Studio/Cursor
   Delete o arquivo do banco de dados
   ```

3. **Recrie o BD:**
   - Inicie o projeto novamente
   - O OpenMU recriará o BD automaticamente
   - A inicialização criará todos os NPCs, incluindo o #350

### Opção 2: Usando Entity Framework (Se Aplicável)

Se o projeto usa Entity Framework Core:

```bash
cd C:\Projects\workspace\OpenMU
dotnet ef database drop --force
dotnet ef database update
```

### Opção 3: Verificar Connection String

1. Abra o arquivo de configuração (appsettings.json ou similar)
2. Verifique o caminho do banco de dados
3. Navegue até esse local e delete o arquivo
4. Reinicie a aplicação

## 📋 Verificação Após Recriação

Após recriar o BD, verifique:

✅ O servidor inicia sem erros  
✅ Você consegue fazer login com sucesso  
✅ Ao entrar no jogo, não aparece "You are disconnected from the server"  
✅ O NPC "Premium Master" aparece em Lorencia próximo ao bar  

## 🎯 Mudanças Que Foram Corrigidas

| Arquivo | Mudança |
|---------|---------|
| `MerchantStores.cs` | Premium Shop slots agora únicos (0-9) |
| `NpcInitialization.cs` | NPC #350 Premium Master adicionado |
| `Lorencia.cs` | Spawn do NPC #350 adicionado |
| `GameMapInfoExtensions.cs` | Erro de compilação corrigido |

## ❓ Dúvidas?

Se o problema persistir após recriar o BD:
1. Verifique se há erros no console durante a inicialização
2. Confirme que o banco foi completamente deletado
3. Limpe a pasta bin/obj e reconstrua a solução

**Status:** ✅ Pronto para testar

