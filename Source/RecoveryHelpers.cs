using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.PawnLoadRecovery
{
    internal static class RecoveryHelpers
    {
        internal static void RefreshGraphics(Pawn pawn, string reason)
        {
            if (pawn == null || PawnLoadRecoveryMod.Settings == null ||
                !PawnLoadRecoveryMod.Settings.refreshPawnGraphics)
                return;

            try
            {
                PawnRenderer renderer = pawn.Drawer?.renderer;
                if (renderer != null)
                {
                    renderer.SetAllGraphicsDirty();
                    Log.Message("[Lilly Pawn Load Recovery] Refreshed graphics for " + pawn.LabelShortCap + " (" + reason + ").");
                }
            }
            catch (Exception ex)
            {
                Log.Warning("[Lilly Pawn Load Recovery] Could not refresh graphics for " + pawn + ": " + ex.Message);
            }
        }

        internal static readonly FieldInfo SocialMemoriesField =
            AccessTools.Field(typeof(MemoryThoughtHandler), "memories");

        internal static readonly FieldInfo JobGiverKeyField =
            AccessTools.Field(typeof(Verse.AI.Job), "jobGiverKey");

        internal static readonly FieldInfo JobGiverThinkTreeField =
            AccessTools.Field(typeof(Verse.AI.Job), "jobGiverThinkTree");

        internal static readonly FieldInfo JobGiverField =
            AccessTools.Field(typeof(Verse.AI.Job), "jobGiver");

        internal static readonly FieldInfo StoryPawnField =
            AccessTools.Field(typeof(Pawn_StoryTracker), "pawn");

        internal static readonly FieldInfo StoryBodyTypeField =
            AccessTools.Field(typeof(Pawn_StoryTracker), "bodyType");

        internal static readonly FieldInfo ApparelPawnField =
            AccessTools.Field(typeof(Pawn_ApparelTracker), "pawn");

        internal static readonly FieldInfo WornApparelField =
            AccessTools.Field(typeof(Pawn_ApparelTracker), "wornApparel");

        internal static readonly FieldInfo LockedApparelField =
            AccessTools.Field(typeof(Pawn_ApparelTracker), "lockedApparel");
    }
}
