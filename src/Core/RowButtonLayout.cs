using System;

namespace LoMSaveManager
{
    /// <summary>
    /// Where a slot row's small framed buttons sit (row-relative, the row is the game's 470x100 slot): right-aligned
    /// in the strip between the save's name and the list's scrollbar. Up to three buttons (命名 / 移動 / 刪除) use
    /// the original size; a fourth (the game's own 標籤 button, added to load rows in game 1.0.6001.4) makes all
    /// four a little narrower so the strip keeps its right edge and the name keeps most of its width.
    /// </summary>
    public struct RowButtonLayout
    {
        /// <summary>The most buttons a row has room for.</summary>
        public const int MaxButtons = 4;

        /// <summary>Top of the buttons inside the row.</summary>
        public const float Top = 20f;

        /// <summary>Height of a button's visible frame.</summary>
        public const float Height = 46f;

        // The last button's right edge (the scrollbar is just right of it).
        private const float RightEdge = 701f;

        private RowButtonLayout(float[] lefts, float width, float fontSize)
        {
            Lefts = lefts;
            Width = width;
            FontSize = fontSize;
        }

        /// <summary>Left edge of each button, left to right.</summary>
        public float[] Lefts { get; }

        /// <summary>Width of a button's visible frame.</summary>
        public float Width { get; }

        public float FontSize { get; }

        /// <summary>The save's name must end here to stay clear of the first button.</summary>
        public float TitleRight
        {
            get { return Lefts[0] - 8f; }
        }

        public static RowButtonLayout For(int count)
        {
            if (count < 1 || count > MaxButtons)
                throw new ArgumentOutOfRangeException("count", count, "A row holds 1.." + MaxButtons + " buttons.");
            var width = count <= 3 ? 74f : 64f;
            var gap = count <= 3 ? 6f : 5f;
            var lefts = new float[count];
            for (var i = 0; i < count; i++)
                lefts[i] = RightEdge - width - (count - 1 - i) * (width + gap);
            return new RowButtonLayout(lefts, width, count <= 3 ? 23f : 21f);
        }
    }
}
