using System;

namespace LoMSaveManager.Tests
{
    internal static class GameShapesTests
    {
        public static void Run(Action<string, Action> test)
        {
            test("row_data_accepts_the_full_save_and_the_6001_5_summary", () =>
            {
                // release_1.0.6001.4 and earlier keep the whole GameSave on a row; 6001.5 keeps a SaveSlotSummary.
                Check.True(GameShapes.IsRowDataType("Mortal.Core.GameSave"));
                Check.True(GameShapes.IsRowDataType("Mortal.Core.SaveSlotSummary"));
            });

            test("row_data_rejects_other_types_and_null", () =>
            {
                Check.False(GameShapes.IsRowDataType("Mortal.Core.AutoGameSave"));
                Check.False(GameShapes.IsRowDataType("Mortal.Core.AutoSaveSlotSummary"));
                Check.False(GameShapes.IsRowDataType("SaveSlotSummary"));
                Check.False(GameShapes.IsRowDataType("System.Object"));
                Check.False(GameShapes.IsRowDataType(""));
                Check.False(GameShapes.IsRowDataType(null));
            });
        }
    }
}
