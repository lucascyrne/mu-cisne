# ⚙️ Guia de Configuração de Rates Customizados

## 🎯 Visão Geral

Este guia explica como configurar os rates (taxas) do seu servidor para criar a experiência desejada de gameplay.

---

## 1️⃣ Antes de Começar

### Arquivos Críticos

1. **Experience Rate:**
   - Arquivo: `src/Persistence/Initialization/GameConfigurationInitializerBase.cs` (linha 40)
   - Propriedade: `ExperienceRate`

2. **Drop Rate (Jewels):**
   - Arquivo: `src/Persistence/Initialization/Updates/AddItemDropGroupForJewelsUpdate075.cs` (linha 123)
   - Propriedade: `Chance`
   - Season 6 Específico: `src/Persistence/Initialization/Updates/AddItemDropGroupForJewelsUpdateSeason6.cs`

3. **Crafting Success Rate:**
   - Arquivo: `src/Persistence/Initialization/VersionSeasonSix/ChaosMixes.cs` (linhas 94-99)
   - Propriedade: `SuccessPercent`

---

## 2️⃣ Configuração de Experience Rate

### Arquivo: `GameConfigurationInitializerBase.cs`

**Localização:** `src/Persistence/Initialization/GameConfigurationInitializerBase.cs` (linha 40)

```csharp
// ANTES:
this.GameConfiguration.ExperienceRate = 1.0f;

// DEPOIS (exemplo para high-rate):
this.GameConfiguration.ExperienceRate = 100.0f;
```

### Opções de Rates

| Rate | Descrição | Tempo para L400 | Recomendado Para |
|------|-----------|-----------------|------------------|
| **1.0f** | Normal (padrão) | 300+ horas | Hardcore/Clássico |
| **10.0f** | Moderado (10x) | 30 horas | Casual + Grind |
| **50.0f** | High (50x) | 6-10 horas | Casual |
| **100.0f** | Very High (100x) | 3-5 horas | Muito Casual |
| **200.0f+** | Extreme | <2 horas | Ultra Casual |

### Recomendação para Seu Servidor

**Opção A - Casual + Engajante (RECOMENDADO):**
```csharp
this.GameConfiguration.ExperienceRate = 100.0f;
```
- Level rápido até 200 (divertido inicial)
- Depois mais lento até 400 (mantém interesse)
- Tempo total: ~5 horas para explorar, ~10 para finish

**Opção B - Moderado:**
```csharp
this.GameConfiguration.ExperienceRate = 50.0f;
```
- Balanço clássico
- Levemente mais rápido que normal
- Tempo total: ~15-20 horas para finish

**Opção C - Lento (Para Hardcore):**
```csharp
this.GameConfiguration.ExperienceRate = 5.0f;
```
- Progressão lenta e significativa
- Cada nível "conta"
- Tempo total: ~60 horas

---

## 3️⃣ Configuração de Drop de Jewels

### Arquivo: `AddItemDropGroupForJewelsUpdate075.cs`

**Localização:** `src/Persistence/Initialization/Updates/AddItemDropGroupForJewelsUpdate075.cs` (linha 123)

```csharp
// Padrão Vanilla:
jewelsDropItemGroup.Chance = 0.001;  // 0.1%

// High Rate (RECOMENDADO):
jewelsDropItemGroup.Chance = 0.005;  // 0.5%

// Extreme:
jewelsDropItemGroup.Chance = 0.01;   // 1.0%
```

### Explicação

A propriedade `Chance` é um decimal entre 0 e 1:
- `0.001` = 0.1% (1 a cada 1000 monstros)
- `0.005` = 0.5% (1 a cada 200 monstros)
- `0.01` = 1.0% (1 a cada 100 monstros)

### Rates Recomendados para Economia Soul

```csharp
// Em AddItemDropGroupForJewelsUpdate075.cs linha 51-56
// Padrão:
this.CreateDropItemGroupForJewels(context, gameConfiguration, 4, null, "...");
// Chance padrão: 0.001 (0.1%)

// NOVO RECOMENDADO (0.5%):
// Altere a linha 123 de:
jewelsDropItemGroup.Chance = 0.001;
// Para:
jewelsDropItemGroup.Chance = 0.005;
```

### Distribuição por Tipo (Opcional)

Se você quer rates diferentes por tipo de jewel:

```csharp
// Bless (mais comum): 0.8%
// Soul (raro): 0.3%
// Chaos (muito raro): 0.15%
// Life (extremo): 0.1%
// Creation (raro): 0.05%
```

Para isso, você precisaria criar múltiplos `DropItemGroup`s com chances diferentes. Isso requer edição mais avançada do código.

---

## 4️⃣ Configuração de Crafting Success Rate

### Arquivo: `ChaosMixes.cs`

**Localização:** `src/Persistence/Initialization/VersionSeasonSix/ChaosMixes.cs` (linhas 85-99)

O método `ItemLevelUpgradeCrafting` calcula a taxa de sucesso automaticamente.

**Padrão:**
```csharp
craftingSettings.SuccessPercent = (byte)(60 - ((targetLevel - 10) / 2 * 5));
```

Isto resulta em:
- +10: 60% sucesso
- +11: 55%
- +12: 50%
- +13: 45%
- +14: 40%
- +15: 35%

**Alternativa: Aumentar 10% em tudo (RECOMENDADO PARA CASUAL)**

Substitua a linha 94:
```csharp
// ANTES:
craftingSettings.SuccessPercent = (byte)(60 - ((targetLevel - 10) / 2 * 5));

// DEPOIS (10% maior em cada):
craftingSettings.SuccessPercent = (byte)(70 - ((targetLevel - 10) / 2 * 5));
```

Resultado:
- +10: 70% sucesso
- +11: 65%
- +12: 60%
- +13: 55%
- +14: 50%
- +15: 45%

---

## 5️⃣ Procedimento Completo de Implementação

### Passo 1: Editar Experience Rate

1. Abra: `src/Persistence/Initialization/GameConfigurationInitializerBase.cs`
2. Localize linha 40: `this.GameConfiguration.ExperienceRate = 1.0f;`
3. Altere para seu rate desejado (ex: `100.0f`)
4. Salve o arquivo

### Passo 2: Editar Drop de Jewels

1. Abra: `src/Persistence/Initialization/Updates/AddItemDropGroupForJewelsUpdate075.cs`
2. Localize linha 123: `jewelsDropItemGroup.Chance = 0.001;`
3. Altere para seu rate desejado (ex: `0.005`)
4. Salve o arquivo

### Passo 3: (Opcional) Editar Crafting Success

1. Abra: `src/Persistence/Initialization/VersionSeasonSix/ChaosMixes.cs`
2. Localize linha 94: `craftingSettings.SuccessPercent = (byte)(60 - ((targetLevel - 10) / 2 * 5));`
3. Altere para aumentar a chance (ex: mudar `60` para `70`)
4. Salve o arquivo

### Passo 4: Recompilar

```powershell
cd C:\Projects\workspace\OpenMU
dotnet clean
dotnet build --configuration Release
```

### Passo 5: Reiniciar Servidor

```powershell
# Kill processo anterior se rodando
taskkill /F /IM dotnet.exe

# Ou simplesmente feche o terminal e abra novo

# Inicie servidor
cd C:\Projects\workspace\OpenMU\src\Startup
dotnet run --configuration Release -- -autostart -resolveIP:loopback
```

---

## 6️⃣ Recomendação Final para Seu Servidor

### Perfil: Casual + Engajante + Soul Currency

```csharp
// GameConfigurationInitializerBase.cs linha 40:
this.GameConfiguration.ExperienceRate = 100.0f;

// AddItemDropGroupForJewelsUpdate075.cs linha 123:
jewelsDropItemGroup.Chance = 0.005;  // 0.5%

// ChaosMixes.cs linha 94:
craftingSettings.SuccessPercent = (byte)(70 - ((targetLevel - 10) / 2 * 5));
```

### Resultado Esperado

```
Gameplay Loop:
- Leva 3-5 horas para atingir nível 200
- Depois 5-10 horas para chegar a 400
- Total: 8-15 horas de jogo divertido
- Jewels dropam consistentemente (1 a cada ~200 kills)
- Crafting é mais forgiving (menos frustração)
- Sistema de Soul Currency funciona bem
```

---

## 7️⃣ Testando as Alterações

Depois de compilar e reiniciar:

1. **Crie uma conta teste**
   - Via Admin Panel: http://localhost/

2. **Crie um personagem**
   - Nome teste, classe qualquer

3. **Teste o XP:**
   - Farm alguns monstros
   - Veja se nível aumenta com a velocidade esperada
   - Se muito rápido/lento, ajuste rate

4. **Teste drops:**
   - Farm ~200-500 monstros
   - Conte quantos jewels caem
   - Taxa deveria ser ~0.5% (1 a cada 200)

5. **Teste crafting:**
   - Tente 10 upgrades +10
   - Média de sucesso deveria ser ~70%

---

## 8️⃣ Troubleshooting

### Problema: XP muito rápido

**Solução:** Diminua `ExperienceRate`
```csharp
// De 100.0f para 50.0f
this.GameConfiguration.ExperienceRate = 50.0f;
```

### Problema: XP muito lento

**Solução:** Aumente `ExperienceRate`
```csharp
// De 50.0f para 150.0f
this.GameConfiguration.ExperienceRate = 150.0f;
```

### Problema: Jewels nunca caem

**Solução:** Aumente chance de drop
```csharp
// De 0.001 para 0.01
jewelsDropItemGroup.Chance = 0.01;
```

### Problema: Upgrade sempre falha

**Solução:** Aumente `SuccessPercent`
```csharp
// De 60 para 70
craftingSettings.SuccessPercent = (byte)(70 - ((targetLevel - 10) / 2 * 5));
```

---

## ✅ Checklist Final

- [ ] Editei `GameConfigurationInitializerBase.cs`
- [ ] Editei `AddItemDropGroupForJewelsUpdate075.cs`
- [ ] Editei `ChaosMixes.cs` (opcional)
- [ ] Recompilei com `dotnet build`
- [ ] Reiniciei o servidor
- [ ] Testei XP em jogo
- [ ] Testei drop de jewels
- [ ] Testei crafting
- [ ] Documentei as mudanças em um arquivo de notas

---

**Pronto!** Seu servidor agora tem rates customizados! 🎉

Se tiver dúvidas sobre algum arquivo específico, consulte a documentação do OpenMU ou a comunidade.

