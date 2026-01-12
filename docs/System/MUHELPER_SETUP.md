# MU Helper - Ajuste de Nível Mínimo

## Problema

O MU Helper está exigindo nível 80+ em vez de permitir desde o nível 1.

## Solução

A configuração foi ajustada no código para `MinLevel = 1`. Para aplicar a mudança:

### Opção 1: Resetar Banco de Dados (Mais Rápido)

Se você está em ambiente de desenvolvimento, pode resetar o banco:

1. Delete o banco de dados PostgreSQL atual
2. Reinicie o servidor OpenMU
3. O servidor criará um novo banco com as configurações corretas

### Opção 2: Atualizar via Admin Panel

1. Acesse `http://localhost/` (Admin Panel)
2. Navegue até `System Configuration` > `Plugin Configuration`
3. Encontre `MU Helper Feature`
4. Altere o campo `MinLevel` de `80` para `1`
5. Clique em `Save`
6. Reinicie o servidor

### Opção 3: Atualizar via SQL (PostgreSQL)

Execute o comando SQL:

```sql
-- Encontrar o ID da configuração do MU Helper
SELECT id FROM plugin_configurations
WHERE plugin_name = 'MU Helper Feature';

-- Atualizar MinLevel (substitua {id} pelo valor encontrado)
UPDATE plugin_configurations
SET configuration_json = jsonb_set(
  configuration_json,
  '{minLevel}',
  '1'::jsonb
)
WHERE plugin_name = 'MU Helper Feature';
```

## Verificação

Após aplicar a solução:

1. Crie um personagem nível 1
2. Pressione `Z` no jogo
3. O MU Helper deve estar acessível (sem mensagem de nível mínimo)

## Após Recompilar

Após compilar o código com as alterações, execute:

```bash
cd C:\Projects\workspace\OpenMU\src\Startup
dotnet run
```

Se o servidor criar um novo banco de dados, as configurações corretas serão aplicadas automaticamente.
