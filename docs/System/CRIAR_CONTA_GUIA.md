# 🎮 Guia Conciso: Criar Conta de Jogador

## ⚡ Passo a Passo Rápido

### 1. Acesso ao Admin Panel

```
URL: http://localhost/
```

Se o servidor está rodando em outra máquina, substitua `localhost` pelo IP.

---

### 2. Navegar para Contas

1. No menu lateral esquerdo, clique em **"Accounts"**
2. Você verá uma tabela com as contas existentes

---

### 3. Criar Nova Conta

Clique no botão **"Create"** no rodapé da tabela.

Uma janela modal aparecerá com os seguintes campos:

| Campo | Descrição | Exemplo |
|-------|-----------|---------|
| **Login Name** | Seu usuário (3-10 caracteres, alfanumérico) | `meujogar` |
| **Password** | Sua senha (até 20 caracteres) | `senha123` |
| **E-Mail** | Opcional | `meu@email.com` |
| **State** | Status da conta | Deixar como `Normal` |
| **Security Code** | Opcional (segurança adicional) | Deixar em branco |

---

### 4. Confirmação

Clique em **"Create"** ou **"Save"** para confirmar.

Sua conta foi criada! ✅

---

## 🎭 Próximo Passo: Criar Personagem

Agora você pode:

1. Abra o **MU Client Launcher**
2. Faça login com suas credenciais
3. Crie um personagem (escolha classe)
4. Comece a jogar!

---

## 🔑 Credenciais Teste (já existem)

Se quiser testar primeiro:

- **Login:** `test300`
- **Senha:** `test300`

---

## ⚙️ Código Referência

Se precisar modificar a lógica de criação de contas:

Arquivo: `src/Web/Shared/Services/AccountService.cs` (linhas 81-106)

A classe `AccountCreationParameters` define as regras de validação.

---

## 📝 Dicas

- Use um nome único para sua conta
- Senha com números e letras é mais segura
- Você pode criar múltiplas contas, mas cada personagem precisa de uma conta
- Para resetar senha, acesse **"Admin Users"** no painel

---

**Pronto para jogar!** 🎉

