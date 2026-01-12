# 🧪 Guia de Teste da Economia do Servidor

## 🎯 Objetivo

Validar se os rates configurados criam uma experiência de jogo **divertida, equilibrada e retencionária**.

---

## Fase 1: Setup Pré-Teste (15 minutos)

### Passo 1.1: Verificar Servidor

```powershell
# Terminal 1: Verificar server rodando
# Acesse: http://localhost/
# Deveria ver admin panel

# Se não rodar:
cd C:\Projects\workspace\OpenMU\src\Startup
dotnet run --configuration Release -- -autostart -resolveIP:loopback
```

### Passo 1.2: Criar Sua Conta Teste

1. Admin Panel → Accounts → Create
2. Login: `seu_nome` (ex: `testador1`)
3. Password: algo memorável (ex: `teste123`)
4. Salve

### Passo 1.3: Criar Personagem

1. Abra MU Client Launcher
2. Faça login com suas credenciais
3. Escolha uma classe (ex: Dark Knight para teste de combate)
4. Nome: algo descritivo (ex: `test_dk_1`)
5. Comece no Lorencia (mapa inicial)

---

## Fase 2: Teste de Experience Rate (30 minutos)

### Objetivo

Validar se a velocidade de leveling está apropriada.

### 2.1: Farm Básico

**O que fazer:**
1. Mate 100 monstros Budge Dragons em Lorencia
2. Tempo: ~5 minutos (monstros perto do spawnpoint)
3. Observe ganho de nível

**Esperado (com ExperienceRate 100.0f):**
- Deve passar de nível 1 → 3-4 em 5 minutos
- Ou ganhar ~20-30% de experiência por kill

**Indicadores:**
| Resultado | Significado | Ação |
|-----------|------------|------|
| Muito rápido (L1→10 em 5 min) | Rate muito alto | Diminua para 50-70 |
| Apropriado (L1→4 em 5 min) | Rate OK | Continuar |
| Muito lento (L1→1 em 5 min) | Rate muito baixo | Aumente para 150-200 |

### 2.2: Progressão de Nível

**Teste de milestone:**
1. Farme até nível 20
2. Cronômetro total
3. Extrapolação para nível 200 (divide por 20, multiplica por 200)

**Esperado (Rate 100.0f):**
- Nível 20 em ~30 minutos
- Extrapolado: Nível 200 em ~300 minutos (~5 horas)
- Nível 400 em ~10 horas (considerando que fica mais lento depois)

### 2.3: Ajuste se Necessário

Se não estiver ok:

**Muito rápido:**
```csharp
// Arquivo: src/Persistence/Initialization/GameConfigurationInitializerBase.cs
// Linha 40: mude 100.0f para 50.0f
this.GameConfiguration.ExperienceRate = 50.0f;
```

**Muito lento:**
```csharp
// Mude 100.0f para 150.0f ou 200.0f
this.GameConfiguration.ExperienceRate = 150.0f;
```

Depois: `dotnet build` → Reinicie servidor

---

## Fase 3: Teste de Drop de Jewels (45 minutos)

### Objetivo

Validar se jewels dropam com a frequência correta.

### 3.1: Farm Contado

**O que fazer:**
1. Selecione um mapa com monstros apropriados (ex: Dungeon, nível 20-50)
2. Mate exatamente 200 monstros
3. Conte quantos jewels caem (Bless, Soul, Chaos, etc)
4. Calcule a taxa real

**Setup:**
- Farm em local seguro (sem PKers)
- Mantenha inventário vazio para colher tudo
- Anote cada jewel que cai

### 3.2: Validação de Taxa

**Esperado (com Chance 0.005 = 0.5%):**

| Jewel | Esperado em 200 kills | Observado | Status |
|-------|----------------------|-----------|--------|
| Qualquer jewel | ~1 | ? | ? |
| Bless | ~1-2 | ? | ? |
| Soul | ~0-1 | ? | ? |
| Chaos | 0-1 | ? | ? |

**Interpretação:**
- Se caiu 0-2 jewels: taxa está ok ou perto
- Se caiu 5+: taxa muito alta (diminua chance)
- Se caiu 0 em 200: taxa muito baixa (aumente chance)

### 3.3: Ajuste se Necessário

**Taxa muito alta (muitos jewels):**
```csharp
// Arquivo: src/Persistence/Initialization/Updates/AddItemDropGroupForJewelsUpdate075.cs
// Linha 123: mude 0.005 para 0.002 ou 0.001
jewelsDropItemGroup.Chance = 0.002;  // 0.2%
```

**Taxa muito baixa (poucos jewels):**
```csharp
// Mude 0.005 para 0.01 ou 0.015
jewelsDropItemGroup.Chance = 0.01;   // 1.0%
```

Depois: `dotnet build` → Reinicie servidor

### 3.4: Verificação de Distribuição

Idealmente, você quer:
- **Bless mais comum** (0.5-1%)
- **Soul moderadamente raro** (0.3-0.5%)
- **Chaos raro** (0.1-0.2%)

Se todos dropam com mesma frequência, o sistema está funcionando. Distribuições diferentes requerem edições mais avançadas.

---

## Fase 4: Teste de Crafting (30 minutos)

### Objetivo

Validar se a taxa de sucesso de upgrade está apropriada (não muito frustrante).

### 4.1: Preparação

1. Farm até nível 30-50
2. Consiga um item de nível 8-9 (para testar +10)
3. Coleta jewels suficientes:
   - 1x Jewel of Chaos
   - 1x Jewel of Bless
   - 1x Jewel of Soul
   - ~2 milhões de Zen

### 4.2: Teste de Upgrade

**O que fazer:**
1. Vá para Chaos Machine (NPC em qualquer cidade)
2. Tente upgrade +10 do seu item
3. Anote resultado: sucesso ou falha
4. Repita 10 vezes se possível (custoso, mas importante)

**Esperado (com SuccessPercent alterado para 70%):**
- ~7 sucessos em 10 tentativas
- ~3 falhas em 10 tentativas
- Nenhuma frustração excessiva

### 4.3: Indicadores

| Resultado | Significado | Ação |
|-----------|------------|------|
| 8-10/10 sucesso | Taxa muito alta | Diminua para 60 |
| 7/10 sucesso | Taxa OK | Continuar |
| 5/10 sucesso | Taxa equilibrada mas rígida | OK para hardcore |
| <4/10 sucesso | Taxa muito baixa | Aumente para 75-80 |

### 4.4: Feedback de Sensação

**Perguntas importantes:**
- Você se sentiu frustrado após falhas?
- Quis continuar ou desistiu?
- Achou justo o risco vs recompensa?

**Respostas:**
- Se MUITO frustrado → aumentar taxa
- Se equilibrado → taxa ok
- Se trivial (sempre passa) → diminuir taxa

---

## Fase 5: Teste de Economia de Moeda (1 hora)

### Objetivo

Validar se o sistema de Jewel of Soul como "high currency" funciona.

### 5.1: Simulação de Gameplay

1. Farm por 1 hora em um mapa apropriado
2. Coleta TODOS os jewels
3. Anote quantos de cada tipo

### 5.2: Análise

**Perguntas:**
- Quantos Souls coletou?
- Quantos Bless?
- Quantos Chaos?

**Esperado (1 hora, Rate 0.5%):**
- ~18-20 Bless (~3/min com 0.5% rate)
- ~9-10 Soul (~1.5/min)
- ~2-3 Chaos (~0.3/min)

**Interpretação:**
- Se coletou muito Soul: pode fazer upgrades caros fácil demais
- Se coletou pouco Soul: upgrades ficarão caros/tediosos
- Balanço: Soul deve ser valor (~1/min), Bless muito comum (~3-5/min)

### 5.3: Simulação de Trade

**Cenário:**
Você coletou:
- 10 Souls
- 20 Bless
- 3 Chaos

**Pergunta:** Você se sentiria satisfeito negociando esses jewels? Eles têm valor?

**Esperado:** SIM
- Souls para vender por bom preço
- Bless para usar/negociar
- Chaos para crafting valioso

---

## Fase 6: Teste de Retenção (Gameplay Loop)

### Objetivo

Verificar se o jogador continua engajado e voltando.

### 6.1: Primeira Sessão (30 min)

1. Farm e levele
2. Faça primeira compra de equip
3. Tente primeiro upgrade

**Perguntas:**
- Se divertiu?
- Sentiu senso de progressão?
- Quer jogar novamente?

### 6.2: Segunda Sessão (1-2 horas depois)

1. Log in novamente
2. Continue progredindo
3. Tente eventos (Blood Castle ou Devil Square)

**Perguntas:**
- Goals estão claros?
- Motivado a continuar?
- Sistema de jewels faz sentido?

### 6.3: Terceira Sessão (Próximo dia)

1. Log in novamente
2. Veja se quer continuar ou já enjoou

**Indicador final:**
- Se voltou = retenção OK ✅
- Se não voltou = problema nas rates/gameplay

---

## Fase 7: Documento de Resultados

### Template de Notas

Crie um arquivo `TESTE_RESULTADOS.md` com:

```markdown
# Resultados do Teste de Economia

## Data: [DATA]
## Rate Configurado: 100.0f (XP) | 0.005 (Jewels) | 70% (Crafting)

### Teste de XP
- Nível 1→4 em 5 min: ✅ OK
- Extrapolação L200: ~5 horas ✅ OK
- Feedback: [SUA OPINIÃO]

### Teste de Jewels
- 200 monstros farmados
- Jewels coletados: 2 Bless, 0 Soul, 0 Chaos
- Taxa calculada: 0.5% ✅ OK
- Feedback: [SUA OPINIÃO]

### Teste de Crafting
- 10 upgrades +10 tentados
- 7 sucessos, 3 falhas
- Taxa de sucesso: 70% ✅ OK
- Feedback: Equilibrado ✅

### Teste de Retenção
- Primeira sessão: 30 min, voltaria? SIM ✅
- Segunda sessão: 2 horas, voltaria? SIM ✅
- Terceira sessão: Voltou no dia seguinte? SIM ✅
- Feedback geral: [SUA OPINIÃO]

### Conclusão
Rates estão OK para: Casual Players ✅
Recomendação: Manter 100.0f XP, 0.5% Jewels, 70% Crafting
Ajustes futuros: [NENHUM POR ENQUANTO / LISTAR]
```

---

## Fase 8: Feedback para Ajustes Futuros

### Se Alterar Rates

**Registre:**
```
Data: XX/XX/2025
Alteração: ExperienceRate de 100.0f para 75.0f
Motivo: XP muito rápido
Resultado: [TESTAR E PREENCHER]
```

Assim você cria histórico de ajustes.

---

## ⚡ Checklist de Teste Completo

- [ ] Servidor rodando sem erros
- [ ] Conta criada e personagem disponível
- [ ] XP rate testado e validado (Fase 2)
- [ ] Drop de jewels testado (Fase 3)
- [ ] Crafting testado (Fase 4)
- [ ] Economia simulada (Fase 5)
- [ ] Retenção verificada (Fase 6)
- [ ] Resultados documentados (Fase 7)
- [ ] Ajustes feitos se necessário
- [ ] Servidor pronto para "play-testing" final

---

## 🎮 Próximos Passos Após Testes

### Se Tudo Passou ✅

1. Convide amigos para testar
2. Recolha feedback deles
3. Documente experiências
4. Faça ajustes finos se necessário

### Se Algo Falhou ❌

1. Identifique qual taxa está errada
2. Ajuste conforme Fase 3/4
3. Recompile e reinicie
4. Reteste apenas aquela métrica
5. Repita até OK

### Próximas Melhorias

Após rates estáveis, considere:
- [ ] Adicionar mais eventos
- [ ] Balancear drop de itens específicos
- [ ] Criar sistema de rewards
- [ ] Implementar ranking system
- [ ] Adicionar cosmetics/cash shop

---

**Parabéns por alcançar este ponto!** 🎉

Seu servidor está pronto para serious testing. Qualquer dúvida, consulte os documentos anteriores ou a comunidade do OpenMU.

Boa sorte e divirta-se! 🎮

