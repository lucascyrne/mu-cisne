// <copyright file="OrganizeChatCommandPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.ChatCommands;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic.PlugIns.ChatCommands.Arguments;
using MUnique.OpenMU.GameLogic.Views.Inventory;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// A chat command plugin which organizes the player's inventory.
/// </summary>
[Guid("D8E9F0A1-B2C3-4D5E-AF7E-8B9C0D1E2F3A")]
[PlugIn("Organize inventory chat command", "Handles the chat command '/organize'. Automatically organizes inventory by stacking items.")]
[ChatCommandHelp(Command, "Organizes your inventory by stacking items together.", typeof(EmptyChatCommandArgs), MinimumStatus)]
public class OrganizeChatCommandPlugIn : ChatCommandPlugInBase<EmptyChatCommandArgs>, IChatCommandPlugIn
{
    private const string Command = "/organize";
    private const CharacterStatus MinimumStatus = CharacterStatus.Normal;

    /// <inheritdoc/>
    public override string Key => Command;

    /// <inheritdoc/>
    public override CharacterStatus MinCharacterStatusRequirement => MinimumStatus;

    /// <inheritdoc/>
    protected override async ValueTask DoHandleCommandAsync(Player player, EmptyChatCommandArgs arguments)
    {
        if (player.Inventory is null)
        {
            await this.ShowMessageToAsync(player, "Inventário indisponível.").ConfigureAwait(false);
            return;
        }

        // Get only inventory items, excluding equipment slots (0-11)
        var items = player.Inventory.Items
            .Where(item => item.ItemSlot >= InventoryConstants.EquippableSlotsCount)
            .ToList();

        if (items.Count == 0)
        {
            await this.ShowMessageToAsync(player, "Seu inventário está vazio.").ConfigureAwait(false);
            return;
        }

        // Sort items by type (stackable first), then by definition
        var sortedItems = items
            .OrderByDescending(item => item.IsStackable())
            .ThenBy(item => item.Definition?.Group)
            .ThenBy(item => item.Definition?.Number)
            .ThenBy(item => item.Level)
            .ToList();

        // Remove all items and notify client
        foreach (var item in items)
        {
            var slot = item.ItemSlot;
            await player.Inventory.RemoveItemAsync(item).ConfigureAwait(false);
            await player.InvokeViewPlugInAsync<IItemRemovedPlugIn>(p => p.RemoveItemAsync(slot)).ConfigureAwait(false);
        }

        // Add items in sorted order and notify client
        int addedCount = 0;
        foreach (var item in sortedItems)
        {
            var success = await player.Inventory.AddItemAsync(item).ConfigureAwait(false);
            if (success)
            {
                await player.InvokeViewPlugInAsync<IItemAppearPlugIn>(p => p.ItemAppearAsync(item)).ConfigureAwait(false);
                addedCount++;
            }
        }

        await this.ShowMessageToAsync(player, $"[OK] Inventário organizado! {addedCount} de {items.Count} itens reorganizados.").ConfigureAwait(false);
    }
}


