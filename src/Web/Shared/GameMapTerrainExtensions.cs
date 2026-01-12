// <copyright file="GameMapTerrainExtensions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.Shared;

using MUnique.OpenMU.GameLogic;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

/// <summary>
/// Extensions for the <see cref="GameMapTerrain"/>.
/// TODO: It's duplicated. Move to a common project.
/// </summary>
public static class GameMapTerrainExtensions
{
    /// <summary>
    /// Renders the terrain into an image with monster spawn point overlays.
    /// </summary>
    /// <param name="terrain">The terrain.</param>
    /// <param name="spawnAreas">Optional collection of monster spawn areas to render.</param>
    /// <returns>The rendered image with terrain and spawn points.</returns>
    public static Image<Rgba32> ToImage(this GameMapTerrain terrain, IEnumerable<object>? spawnAreas = null)
    {
        var bitmap = new Image<Rgba32>(0x100, 0x100);

        // Render terrain base
        for (int y = 0; y < 0x100; y++)
        {
            for (int x = 0; x < 0x100; x++)
            {
                var color = Color.Black;
                if (terrain.SafezoneMap[y, x])
                {
                    color = Color.Gray;
                }
                else if (terrain.WalkMap[y, x])
                {
                    color = Color.SpringGreen;
                }

                bitmap[x, y] = color;
            }
        }

        // Overlay spawn points if provided
        if (spawnAreas != null)
        {
            RenderSpawnPoints(bitmap, spawnAreas);
        }

        return bitmap;
    }

    /// <summary>
    /// Renders spawn point areas onto the bitmap with semi-transparent overlay.
    /// </summary>
    private static void RenderSpawnPoints(Image<Rgba32> bitmap, IEnumerable<object> spawnAreas)
    {
        foreach (var spawn in spawnAreas)
        {
            // Try to get coordinates from dynamic spawn area object
            if (TryGetSpawnCoordinates(spawn, out var x1, out var y1, out var x2, out var y2))
            {
                var startX = Math.Min(x1, x2);
                var endX = Math.Max(x1, x2);
                var startY = Math.Min(y1, y2);
                var endY = Math.Max(y1, y2);

                var spawnColor = new Rgba32(138, 43, 226, 100); // Indigo with transparency
                for (int y = startY; y <= endY && y < 0x100; y++)
                {
                    for (int x = startX; x <= endX && x < 0x100; x++)
                    {
                        if (x >= 0 && y >= 0)
                        {
                            BlendPixel(bitmap, x, y, spawnColor);
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Attempts to extract spawn coordinates from a spawn area object using reflection.
    /// </summary>
    private static bool TryGetSpawnCoordinates(object spawn, out byte x1, out byte y1, out byte x2, out byte y2)
    {
        x1 = x2 = y1 = y2 = 0;

        try
        {
            var type = spawn.GetType();
            var x1Prop = type.GetProperty("X1");
            var y1Prop = type.GetProperty("Y1");
            var x2Prop = type.GetProperty("X2");
            var y2Prop = type.GetProperty("Y2");

            if (x1Prop?.GetValue(spawn) is byte x1Val &&
                y1Prop?.GetValue(spawn) is byte y1Val &&
                x2Prop?.GetValue(spawn) is byte x2Val &&
                y2Prop?.GetValue(spawn) is byte y2Val)
            {
                x1 = x1Val;
                y1 = y1Val;
                x2 = x2Val;
                y2 = y2Val;
                return true;
            }
        }
        catch
        {
            // Silently ignore if reflection fails
        }

        return false;
    }

    /// <summary>
    /// Blends a color onto a pixel using alpha blending.
    /// </summary>
    private static void BlendPixel(Image<Rgba32> bitmap, int x, int y, Rgba32 color)
    {
        var existing = bitmap[x, y];
        var alpha = color.A / 255f;
        var invAlpha = 1 - alpha;

        var blended = new Rgba32(
            (byte)(color.R * alpha + existing.R * invAlpha),
            (byte)(color.G * alpha + existing.G * invAlpha),
            (byte)(color.B * alpha + existing.B * invAlpha),
            255);

        bitmap[x, y] = blended;
    }
}