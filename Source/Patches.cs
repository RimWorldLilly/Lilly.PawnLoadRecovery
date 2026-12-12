using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace Lilly.PawnLoadRecovery
{
    /// <summary>
    /// During cross-reference resolution, suppresses only missing Pawn references
    /// owned by Thought_Memory records. This is deliberately narrower than a global Pawn-ref fallback.
    /// </summary>
    [HarmonyPatch]
    internal static class Patch_MissingPawnReferenceInThoughtMemory
    {
        private static readonly FieldInfo ObjectsByLoadId =
            AccessTools.Field(typeof(LoadedObjectDirectory), "allObjectsByLoadID");

        private static readonly FieldInfo ThingsByThingId =
            AccessTools.Field(typeof(LoadedObjectDirectory), "allThingsByThingID");

        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(LoadedObjectDirectory), nameof(LoadedObjectDirectory.ObjectWithLoadID));
        }

        private static bool Prefix(
            LoadedObjectDirectory __instance,
            MethodBase __originalMethod,
            string loadID,
            ref object __result)
        {
            if (PawnLoadRecoveryMod.Settings == null ||
                !PawnLoadRecoveryMod.Settings.repairMissingSocialReferences)
                return true;

            if (__originalMethod == null || !__originalMethod.IsGenericMethod ||
                __originalMethod.GetGenericArguments()[0] != typeof(Pawn))
                return true;

            if (!(Scribe.loader?.curParent is Thought_Memory))
                return true;

            if (string.IsNullOrEmpty(loadID) || loadID == "null")
                return true;

            IDictionary byLoadId = ObjectsByLoadId?.GetValue(__instance) as IDictionary;
            // If the expected directory is unavailable, do not guess that a reference is missing.
            if (byLoadId == null)
                return true;
            if (byLoadId.Contains(loadID))
                return true;

            IDictionary byThingId = ThingsByThingId?.GetValue(__instance) as IDictionary;
            if (byThingId != null)
            {
                int thingId;
                try
                {
                    thingId = Thing.IDNumberFromThingID(loadID);
                }
                catch
                {
                    thingId = -1;
                }

                if (thingId >= 0 && byThingId.Contains(thingId))
                    return true;
            }

            __result = null;
            return false;
        }
    }

    [HarmonyPatch(typeof(MemoryThoughtHandler), nameof(MemoryThoughtHandler.ExposeData))]
    internal static class Patch_RemoveInvalidSocialMemories
    {
        private static void Postfix(MemoryThoughtHandler __instance)
        {
            if (Scribe.mode != LoadSaveMode.PostLoadInit ||
                PawnLoadRecoveryMod.Settings == null ||
                !PawnLoadRecoveryMod.Settings.removeInvalidSocialMemories)
                return;

            List<Thought_Memory> memories =
                RecoveryHelpers.SocialMemoriesField?.GetValue(__instance) as List<Thought_Memory>;
            if (memories == null)
                return;

            int removed = memories.RemoveAll(memory =>
                memory is Thought_MemorySocial socialMemory && socialMemory.otherPawn == null);

            if (removed > 0)
            {
                Log.Warning("[Lilly Pawn Load Recovery] Removed " + removed +
                    " social memory record(s) with missing other Pawn references.");
            }
        }
    }

    /// <summary>
    /// Clears only a stale think-node link before vanilla PostLoadInit tries to resolve it.
    /// The current Job itself and its targets remain intact.
    /// </summary>
    [HarmonyPatch(typeof(Job), nameof(Job.ExposeData))]
    internal static class Patch_ClearMissingThinkNodeLink
    {
        private static void Prefix(Job __instance)
        {
            if (Scribe.mode != LoadSaveMode.PostLoadInit ||
                PawnLoadRecoveryMod.Settings == null ||
                !PawnLoadRecoveryMod.Settings.clearMissingThinkNodeLinks)
                return;

            FieldInfo keyField = RecoveryHelpers.JobGiverKeyField;
            FieldInfo treeField = RecoveryHelpers.JobGiverThinkTreeField;
            FieldInfo giverField = RecoveryHelpers.JobGiverField;
            if (keyField == null || treeField == null || giverField == null)
                return;

            int key = (int)keyField.GetValue(__instance);
            if (key == -1)
                return;

            ThinkTreeDef tree = treeField.GetValue(__instance) as ThinkTreeDef;
            ThinkNode resolvedNode;
            bool found = false;
            try
            {
                found = tree != null && tree.TryGetThinkNodeWithSaveKey(key, out resolvedNode);
            }
            catch (Exception ex)
            {
                Log.Warning("[Lilly Pawn Load Recovery] Think-node lookup failed for saved key " + key + ": " + ex.Message);
            }

            if (found)
                return;

            keyField.SetValue(__instance, -1);
            giverField.SetValue(__instance, null);
            Log.Warning("[Lilly Pawn Load Recovery] Cleared stale job think-node key " + key + ". The job itself was preserved.");
        }
    }

    [HarmonyPatch(typeof(Pawn_StoryTracker), nameof(Pawn_StoryTracker.ExposeData))]
    internal static class Patch_RepairMissingPawnBodyType
    {
        private static void Postfix(Pawn_StoryTracker __instance)
        {
            if (Scribe.mode != LoadSaveMode.PostLoadInit ||
                PawnLoadRecoveryMod.Settings == null ||
                !PawnLoadRecoveryMod.Settings.repairAppearanceDefaults)
                return;

            FieldInfo bodyTypeField = RecoveryHelpers.StoryBodyTypeField;
            Pawn pawn = RecoveryHelpers.StoryPawnField?.GetValue(__instance) as Pawn;
            if (bodyTypeField == null || pawn == null || bodyTypeField.GetValue(__instance) != null)
                return;

            BodyTypeDef fallback = null;
            if (pawn.DevelopmentalStage.Child() && BodyTypeDefOf.Child != null)
                fallback = BodyTypeDefOf.Child;
            else if (pawn.gender == Gender.Female)
                fallback = BodyTypeDefOf.Female;
            else
                fallback = BodyTypeDefOf.Male;

            if (fallback == null)
            {
                List<BodyTypeDef> allBodyTypes = DefDatabase<BodyTypeDef>.AllDefsListForReading;
                if (allBodyTypes.Count > 0)
                    fallback = allBodyTypes[0];
            }

            if (fallback == null)
                return;

            bodyTypeField.SetValue(__instance, fallback);
            Log.Warning("[Lilly Pawn Load Recovery] Restored missing body type for " + pawn.LabelShortCap + " using " + fallback.defName + ".");
            RecoveryHelpers.RefreshGraphics(pawn, "body type recovery");
        }
    }

    [HarmonyPatch(typeof(Pawn_ApparelTracker), nameof(Pawn_ApparelTracker.ExposeData))]
    internal static class Patch_RepairMissingApparelContainer
    {
        private static void Postfix(Pawn_ApparelTracker __instance)
        {
            if (Scribe.mode != LoadSaveMode.PostLoadInit ||
                PawnLoadRecoveryMod.Settings == null ||
                !PawnLoadRecoveryMod.Settings.repairMissingApparelContainer)
                return;

            FieldInfo wornField = RecoveryHelpers.WornApparelField;
            if (wornField == null || wornField.GetValue(__instance) != null)
                return;

            wornField.SetValue(__instance, new ThingOwner<Apparel>(__instance));

            FieldInfo lockedField = RecoveryHelpers.LockedApparelField;
            if (lockedField != null && lockedField.GetValue(__instance) == null)
                lockedField.SetValue(__instance, new List<Apparel>());

            Pawn pawn = RecoveryHelpers.ApparelPawnField?.GetValue(__instance) as Pawn;
            Log.Warning("[Lilly Pawn Load Recovery] Recreated an empty apparel container for " +
                (pawn != null ? pawn.LabelShortCap : "an unknown Pawn") +
                ". Missing apparel items cannot be reconstructed from absent save data.");
            RecoveryHelpers.RefreshGraphics(pawn, "apparel container recovery");
        }
    }
}
