// <copyright file="TimeChatCommandPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.ChatCommands;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.PlugIns.ChatCommands.Arguments;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// A chat command plugin which shows server time.
/// </summary>
[Guid("A3B2C1D0-E9F8-4A7B-8C6D-F5E4D3C2B1A0")]
[PlugIn("Time chat command", "Handles the chat command '/time'. Shows the current server time.")]
[ChatCommandHelp(Command, "Shows the current server time (UTC).", typeof(EmptyChatCommandArgs), MinimumStatus)]
public class TimeChatCommandPlugIn : ChatCommandPlugInBase<EmptyChatCommandArgs>, IChatCommandPlugIn
{
    private const string Command = "/time";
    private const CharacterStatus MinimumStatus = CharacterStatus.Normal;

    /// <inheritdoc/>
    public override string Key => Command;

    /// <inheritdoc/>
    public override CharacterStatus MinCharacterStatusRequirement => MinimumStatus;

    /// <inheritdoc/>
    protected override async ValueTask DoHandleCommandAsync(Player player, EmptyChatCommandArgs arguments)
    {
        var serverTime = DateTime.UtcNow;
        var localTime = TimeZoneInfo.ConvertTimeFromUtc(serverTime, TimeZoneInfo.Local);

        var message = $"Horário do Servidor - UTC: {serverTime:yyyy-MM-dd HH:mm:ss} | Local: {localTime:HH:mm:ss}";
        await this.ShowMessageToAsync(player, message).ConfigureAwait(false);
    }
}
