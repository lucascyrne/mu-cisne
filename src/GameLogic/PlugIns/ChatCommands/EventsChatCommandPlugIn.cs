// <copyright file="EventsChatCommandPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.ChatCommands;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.PlugIns.ChatCommands.Arguments;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// A chat command plugin which shows upcoming events.
/// </summary>
[Guid("B4C3D2E1-F0A9-4B8C-9D7E-A6F5E4D3C2B1")]
[PlugIn("Events chat command", "Handles the chat command '/events'. Shows upcoming scheduled events.")]
[ChatCommandHelp(Command, "Shows upcoming scheduled events (Blood Castle, Devil Square, Chaos Castle, Happy Hour).", typeof(EmptyChatCommandArgs), MinimumStatus)]
public class EventsChatCommandPlugIn : ChatCommandPlugInBase<EmptyChatCommandArgs>, IChatCommandPlugIn
{
    private const string Command = "/events";
    private const CharacterStatus MinimumStatus = CharacterStatus.Normal;

    /// <inheritdoc/>
    public override string Key => Command;

    /// <inheritdoc/>
    public override CharacterStatus MinCharacterStatusRequirement => MinimumStatus;

    /// <inheritdoc/>
    protected override async ValueTask DoHandleCommandAsync(Player player, EmptyChatCommandArgs arguments)
    {
        var messages = new List<string>
        {
            "=== Eventos Agendados ===",
            "Blood Castle: Verifique os horários no servidor",
            "Devil Square: Verifique os horários no servidor",
            "Chaos Castle: Verifique os horários no servidor",
            "Happy Hour: Verifique os horários no servidor",
            "",
            "Dica: Use /list para ver todos os comandos disponíveis",
        };

        foreach (var message in messages)
        {
            await this.ShowMessageToAsync(player, message).ConfigureAwait(false);
        }
    }
}
