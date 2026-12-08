using System;
using System.Linq;

namespace LoMSaveManager.Tests
{
    /// <summary>
    /// Where a row's small buttons sit. Game 1.0.6001.4 added its own 標籤 button to every load row, so a load row
    /// now carries four buttons (命名 / 移動 / 標籤 / 刪除) in the strip that used to hold three.
    /// </summary>
    internal static class RowButtonLayoutTests
    {
        public static void Run(Action<string, Action> test)
        {
            test("three_row_buttons_keep_their_original_places", () =>
            {
                var layout = RowButtonLayout.For(3);
                Check.Equal("467,547,627", string.Join(",", layout.Lefts.Select(x => x.ToString("0"))));
                Check.Equal(74f, layout.Width);
                Check.Equal(23f, layout.FontSize);
                // A lone 刪除 (a broken save) stays in the last place.
                Check.Equal("627", string.Join(",", RowButtonLayout.For(1).Lefts.Select(x => x.ToString("0"))));
            });

            test("four_row_buttons_share_the_same_strip_without_overlapping", () =>
            {
                var three = RowButtonLayout.For(3);
                var four = RowButtonLayout.For(4);
                Check.Equal(4, four.Lefts.Length);
                // Same right edge as before: the list's scrollbar sits just right of it.
                Check.Equal(three.Lefts[2] + three.Width, four.Lefts[3] + four.Width);
                for (var i = 1; i < four.Lefts.Length; i++)
                    Check.True(four.Lefts[i] >= four.Lefts[i - 1] + four.Width + 4f);
                // The save's name starts at 145 and was 300 wide: it may lose a little width, not most of it.
                Check.True(four.TitleRight >= 400f);
                Check.True(four.TitleRight < four.Lefts[0]);
                Check.True(four.Width >= 60f);
            });

            test("row_button_layout_rejects_counts_it_has_no_room_for", () =>
            {
                Check.Throws<ArgumentOutOfRangeException>(() => RowButtonLayout.For(0));
                Check.Throws<ArgumentOutOfRangeException>(() => RowButtonLayout.For(5));
            });
        }
    }
}
