// <copyright file="ShowLoginWindowPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView.Login;

using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.GameLogic.Views.Login;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The default implementation of the <see cref="IShowLoginWindowPlugIn"/> which is forwarding everything to the game client with specific data packets.
/// </summary>
[PlugIn(nameof(ShowLoginWindowPlugIn), "The default implementation of the IShowLoginWindowPlugIn which is forwarding everything to the game client with specific data packets.")]
[Guid("c5240952-1870-4f09-a3e4-9f6413845a23")]
public class ShowLoginWindowPlugIn : IShowLoginWindowPlugIn
{
    private readonly RemotePlayer _player;
    private readonly ILogger<ShowLoginWindowPlugIn>? _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ShowLoginWindowPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public ShowLoginWindowPlugIn(RemotePlayer player)
    {
        this._player = player;
        this._logger = player.GameServerContext.LoggerFactory.CreateLogger<ShowLoginWindowPlugIn>();
    }

    /// <inheritdoc/>
    public async ValueTask ShowLoginWindowAsync()
    {
        var connection = this._player.Connection;
        if (connection is null)
        {
            return;
        }

        try
        {
            int Write()
            {
                var size = GameServerEnteredRef.Length;
                var span = connection.Output.GetSpan(size)[..size];
                var packet = new GameServerEnteredRef(span)
                {
                    PlayerId = ViewExtensions.ConstantPlayerId,
                };

                var versionBytes = ClientVersionResolver.Resolve(this._player.ClientVersion);
                if (versionBytes.Length >= 5)
                {
                    versionBytes.CopyTo(packet.Version);
                }
                else
                {
                    this._logger?.LogWarning("Client version bytes not properly configured for {clientVersion}", this._player.ClientVersion);
                }

                return size;
            }

            await connection.SendAsync(Write).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            this._logger?.LogError(ex, "Error sending login window packet");
            throw;
        }
    }
}