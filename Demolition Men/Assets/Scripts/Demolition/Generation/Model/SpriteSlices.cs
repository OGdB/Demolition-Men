using System.Collections.Generic;
using UnityEngine;

namespace Demolition.Generation
{
    /// <summary>Cuts a sprite's pixels into blocks of about one cell, for a background piece that falls apart.</summary>
    public static class SpriteSlices
    {
        /// <summary>The blocks of a picture of this many pixels, row by row: together they cover
        /// it exactly. One block when it is no bigger than about a cell.</summary>
        public static List<RectInt> Cut(int width, int height, float pixelsPerCell)
        {
            int columns = Mathf.Max(1, Mathf.RoundToInt(width / pixelsPerCell));
            int rows = Mathf.Max(1, Mathf.RoundToInt(height / pixelsPerCell));
            var blocks = new List<RectInt>(columns * rows);
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < columns; c++)
                {
                    int x = width * c / columns, y = height * r / rows;
                    blocks.Add(new RectInt(x, y, width * (c + 1) / columns - x, height * (r + 1) / rows - y));
                }
            return blocks;
        }
    }
}
