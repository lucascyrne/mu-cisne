// <copyright file="StatsChatCommandPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.ChatCommands;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.PlugIns.ChatCommands.Arguments;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// A chat command plugin which shows character statistics.
/// </summary>
[Guid("F5C7D9E1-2B4A-4F8C-9A3B-E7C2D1F5A9B2")]
[PlugIn("Stats chat command", "Handles the chat command '/stats'. Shows character statistics like level, experience, and attributes.")]
[ChatCommandHelp(Command, "Shows your character statistics (level, experience, attributes, inventory slots).", typeof(EmptyChatCommandArgs), MinimumStatus)]
public class StatsChatCommandPlugIn : ChatCommandPlugInBase<EmptyChatCommandArgs>, IChatCommandPlugIn
{
    private const string Command = "/stats";
    private const CharacterStatus MinimumStatus = CharacterStatus.Normal;

    /// <inheritdoc/>
    public override string Key => Command;

    /// <inheritdoc/>
    public override CharacterStatus MinCharacterStatusRequirement => MinimumStatus;

    /// <inheritdoc/>
    protected override async ValueTask DoHandleCommandAsync(Player player, EmptyChatCommandArgs arguments)
    {
        if (player.SelectedCharacter is null || player.Attributes is null)
        {
            return;
        }

        var character = player.SelectedCharacter;
        var attributes = player.Attributes;
        var level = (byte?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.Level] ?? 0;
        var resets = (int?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.Resets] ?? 0;

        var messages = new List<string>
        {
            $"=== {character.Name} ===",
            $"Nivel: {level}",
            $"Experiencia: {character.Experience:N0}",
            $"Resets: {resets}",
            $"Pontos disponíveis: {character.LevelUpPoints}",
            $"",
            $"=== Atributos ===",
            $"Força: {(int?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.BaseStrength] ?? 0}",
            $"Agilidade: {(int?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.BaseAgility] ?? 0}",
            $"Vitalidade: {(int?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.BaseVitality] ?? 0}",
            $"Energia: {(int?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.BaseEnergy] ?? 0}",
            $"Comando: {(int?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.BaseLeadership] ?? 0}",
            $"",
            $"=== Status ===",
            $"HP: {(int?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.CurrentHealth] ?? 0} / {(int?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.MaximumHealth] ?? 0}",
            $"Mana: {(int?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.CurrentMana] ?? 0} / {(int?)attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.MaximumMana] ?? 0}",
            $"Zen: {player.Money:N0}",
        };

        foreach (var message in messages)
        {
            await this.ShowMessageToAsync(player, message).ConfigureAwait(false);
        }
    }
}
