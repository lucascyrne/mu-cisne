// <copyright file="SaveKeyConfigurationAction.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Character;

/// <summary>
/// Action to save the players key configuration (hotkeys for skills, potions etc.).
/// Filters out premium shop hotkey shortcuts to prevent using the X key to open premium shops.
/// </summary>
public class SaveKeyConfigurationAction
{
    /// <summary>
    /// The hotkey action type value for "Open Shop" in MU client (0x10).
    /// Used to identify and disable premium shop shortcuts like the X key hotkey.
    /// </summary>
    private const byte OpenShopActionType = 0x10;

    /// <summary>
    /// Saves the key configuration, filtering out premium shop hotkeys.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="keyConfiguration">The key configuration.</param>
    public void SaveKeyConfiguration(Player player, byte[] keyConfiguration)
    {
        if (player.SelectedCharacter is { } character)
        {
            character.KeyConfiguration = this.RemoveShopShortcuts(keyConfiguration);
        }
    }

    /// <summary>
    /// Removes premium shop hotkey shortcuts from the key configuration.
    /// Hotkeys are stored as 3-byte entries: [key, actionType, value].
    /// We filter out entries where actionType == 0x10 (Open Shop).
    /// </summary>
    private byte[] RemoveShopShortcuts(byte[]? config)
    {
        if (config == null || config.Length < 3)
        {
            return config ?? Array.Empty<byte>();
        }

        var filtered = new byte[config.Length];
        Array.Copy(config, filtered, config.Length);

        // Process 3-byte hotkey blocks
        for (int i = 1; i < filtered.Length; i += 3)
        {
            if (filtered[i] == OpenShopActionType)
            {
                // Zero out the shop shortcut entry to maintain alignment
                filtered[i - 1] = 0;
                filtered[i] = 0;
                if (i + 1 < filtered.Length)
                {
                    filtered[i + 1] = 0;
                }
            }
        }

        return filtered;
    }
}