// <copyright file="RankingChatCommandPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.ChatCommands;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.PlugIns.ChatCommands.Arguments;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// A chat command plugin which shows player ranking.
/// </summary>
[Guid("C5D4E3F2-A1B0-5C9D-AE8F-B7A6F5E4D3C2")]
[PlugIn("Ranking chat command", "Handles the chat command '/ranking'. Shows top online players by level.")]
[ChatCommandHelp(Command, "Shows top 10 online players sorted by level.", typeof(EmptyChatCommandArgs), MinimumStatus)]
public class RankingChatCommandPlugIn : ChatCommandPlugInBase<EmptyChatCommandArgs>, IChatCommandPlugIn
{
    private const string Command = "/ranking";
    private const CharacterStatus MinimumStatus = CharacterStatus.Normal;

    /// <inheritdoc/>
    public override string Key => Command;

    /// <inheritdoc/>
    public override CharacterStatus MinCharacterStatusRequirement => MinimumStatus;

    /// <inheritdoc/>
    protected override async ValueTask DoHandleCommandAsync(Player player, EmptyChatCommandArgs arguments)
    {
        var topPlayers = new List<(string Name, byte Level)>();

        await player.GameContext.ForEachPlayerAsync(p =>
        {
            if (p.SelectedCharacter is not null && p.Attributes is not null && !p.PlayerState.CurrentState.IsDisconnectedOrFinished())
            {
                var level = (byte?)p.Attributes[MUnique.OpenMU.GameLogic.Attributes.Stats.Level] ?? 0;
                topPlayers.Add((p.SelectedCharacter.Name ?? "Unknown", level));
            }

            return Task.CompletedTask;
        }).ConfigureAwait(false);

        // Sort by level descending, then by name
        var sorted = topPlayers.OrderByDescending(x => x.Level).ThenBy(x => x.Name).Take(10).ToList();

        var messages = new List<string>
        {
            "=== Top 10 Jogadores Online ===",
            "Pos | Nome                          | Nível",
            "----+-------------------------------+-------",
        };

        for (int i = 0; i < sorted.Count; i++)
        {
            var (name, level) = sorted[i];
            var posStr = (i + 1).ToString().PadRight(3);
            var nameStr = name.PadRight(31);
            messages.Add($"{posStr} | {nameStr} | {level}");
        }

        if (sorted.Count == 0)
        {
            messages.Add("Nenhum jogador online");
        }

        foreach (var message in messages)
        {
            await this.ShowMessageToAsync(player, message).ConfigureAwait(false);
        }
    }
}
