using System;
using System.Collections.Generic;

namespace LoMSaveManager
{
    /// <summary>Game member types that differ between game builds the mod supports.</summary>
    public static class GameShapes
    {
        /// <summary>
        /// Types of the private <c>_currentData</c> field on the game's load/save rows (LoadSlotPanel, SaveSlotPanel):
        /// the whole save up to release_1.0.6001.4, a cached SaveSlotSummary from release_1.0.6001.5 on.
        /// The mod only clears the field (on a row whose save could not be read), so either one will do.
        /// </summary>
        public static readonly IReadOnlyList<string> RowDataTypes = new[]
        {
            "Mortal.Core.GameSave",
            "Mortal.Core.SaveSlotSummary",
        };

        /// <summary>True when <paramref name="fullName"/> is one of <see cref="RowDataTypes"/>.</summary>
        public static bool IsRowDataType(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return false;
            foreach (var type in RowDataTypes)
                if (string.Equals(type, fullName, StringComparison.Ordinal)) return true;
            return false;
        }
    }
}
