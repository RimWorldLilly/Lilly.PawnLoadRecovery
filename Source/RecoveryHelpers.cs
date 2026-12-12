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
        internal static bool IsLoadingPass =>
            Scribe.mode == LoadSaveMode.LoadingVars ||
            Scribe.mode == LoadSaveMode.ResolvingCrossRefs ||
            Scribe.mode == LoadSaveMode.PostLoadInit;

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

        internal static bool ClearBattleHistory(BattleLog battleLog)
        {
            return ClearList<Battle>(BattleLogBattlesField, battleLog);
        }

        internal static bool ClearPawnMemories(MemoryThoughtHandler handler)
        {
            if (handler == null || MemoriesField == null || TemporaryMemoriesField == null)
                return false;

            return ClearList<Thought_Memory>(MemoriesField, handler) &&
                   ClearList<Thought_Memory>(TemporaryMemoriesField, handler);
        }

        internal static bool ClearRelationshipRecords(RelationshipRecords relationshipRecords)
        {
            return ClearDictionary<int, RelationshipRecord>(RelationshipRecordsField, relationshipRecords);
        }

        internal static bool ClearPawnRelationships(Pawn_RelationsTracker tracker)
        {
            if (tracker == null ||
                DirectRelationsField == null ||
                VirtualRelationsField == null ||
                PregnancyApproachesField == null ||
                PawnsWithDirectRelationsField == null)
                return false;

            bool cleared =
                ClearList<DirectPawnRelation>(DirectRelationsField, tracker) &&
                ClearList<VirtualPawnRelation>(VirtualRelationsField, tracker) &&
                ClearDictionary<Pawn, PregnancyApproach>(PregnancyApproachesField, tracker) &&
                ClearHashSet<Pawn>(PawnsWithDirectRelationsField, tracker);

            if (!cleared)
                return false;

            // Invalidate derived family caches and clear the rescue-quest Pawn link.
            ClearHashSet<Pawn>(CachedFamilyByBloodField, tracker);
            if (FamilyByBloodIsCachedField != null)
                FamilyByBloodIsCachedField.SetValue(tracker, false);
            if (RelativeInvolvedInRescueQuestField != null)
                RelativeInvolvedInRescueQuestField.SetValue(tracker, null);
            if (RomanceEnableTickField != null)
                RomanceEnableTickField.SetValue(tracker, -1);

            return true;
        }

        internal static void ExposePreservedRelationSettings(Pawn_RelationsTracker tracker)
        {
            // Keep non-relationship flags/settings while omitting the relation collections and
            // the relative-in-rescue-quest Pawn reference.
            Scribe_Values.Look(ref tracker.everSeenByPlayer, "everSeenByPlayer", true, false);
            Scribe_Values.Look(ref tracker.canGetRescuedThought, "canGetRescuedThought", true, false);
            Scribe_Values.Look(ref tracker.nextMarriageNameChange, "nextMarriageNameChange", MarriageNameChange.NoChange, false);
            Scribe_Values.Look(ref tracker.hidePawnRelations, "hidePawnRelations", false, false);
            Scribe_Values.Look(ref tracker.romanceEnableTick, "romanceEnableTick", 0, false);
        }

        internal static bool ClearPawnBattleReference(Pawn_RecordsTracker tracker)
        {
            if (tracker == null || PawnBattleActiveField == null || PawnBattleExitTickField == null)
                return false;

            PawnBattleActiveField.SetValue(tracker, null);
            PawnBattleExitTickField.SetValue(tracker, 0);
            return true;
        }

        private static bool ClearList<T>(FieldInfo field, object owner)
        {
            if (field == null || owner == null)
                return false;

            List<T> list = field.GetValue(owner) as List<T>;
            if (list == null)
                field.SetValue(owner, new List<T>());
            else
                list.Clear();

            return true;
        }

        private static bool ClearDictionary<TKey, TValue>(FieldInfo field, object owner)
        {
            if (field == null || owner == null)
                return false;

            Dictionary<TKey, TValue> dictionary =
                field.GetValue(owner) as Dictionary<TKey, TValue>;
            if (dictionary == null)
                field.SetValue(owner, new Dictionary<TKey, TValue>());
            else
                dictionary.Clear();

            return true;
        }

        private static bool ClearHashSet<T>(FieldInfo field, object owner)
        {
            if (field == null || owner == null)
                return false;

            HashSet<T> set = field.GetValue(owner) as HashSet<T>;
            if (set == null)
                field.SetValue(owner, new HashSet<T>());
            else
                set.Clear();

            return true;
        }

        internal static readonly FieldInfo SocialMemoriesField =
            AccessTools.Field(typeof(MemoryThoughtHandler), "memories");

        private static readonly FieldInfo MemoriesField =
            AccessTools.Field(typeof(MemoryThoughtHandler), "memories");

        private static readonly FieldInfo TemporaryMemoriesField =
            AccessTools.Field(typeof(MemoryThoughtHandler), "tmpMemories");

        private static readonly FieldInfo BattleLogBattlesField =
            AccessTools.Field(typeof(BattleLog), "battles");

        private static readonly FieldInfo RelationshipRecordsField =
            AccessTools.Field(typeof(RelationshipRecords), "records");

        private static readonly FieldInfo DirectRelationsField =
            AccessTools.Field(typeof(Pawn_RelationsTracker), "directRelations");

        private static readonly FieldInfo VirtualRelationsField =
            AccessTools.Field(typeof(Pawn_RelationsTracker), "virtualRelations");

        private static readonly FieldInfo PregnancyApproachesField =
            AccessTools.Field(typeof(Pawn_RelationsTracker), "pregnancyApproaches");

        private static readonly FieldInfo PawnsWithDirectRelationsField =
            AccessTools.Field(typeof(Pawn_RelationsTracker), "pawnsWithDirectRelationsWithMe");

        private static readonly FieldInfo CachedFamilyByBloodField =
            AccessTools.Field(typeof(Pawn_RelationsTracker), "cachedFamilyByBlood");

        private static readonly FieldInfo FamilyByBloodIsCachedField =
            AccessTools.Field(typeof(Pawn_RelationsTracker), "familyByBloodIsCached");

        private static readonly FieldInfo RelativeInvolvedInRescueQuestField =
            AccessTools.Field(typeof(Pawn_RelationsTracker), "relativeInvolvedInRescueQuest");

        private static readonly FieldInfo RomanceEnableTickField =
            AccessTools.Field(typeof(Pawn_RelationsTracker), "romanceEnableTick");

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

        private static readonly FieldInfo PawnBattleActiveField =
            AccessTools.Field(typeof(Pawn_RecordsTracker), "battleActive");

        private static readonly FieldInfo PawnBattleExitTickField =
            AccessTools.Field(typeof(Pawn_RecordsTracker), "battleExitTick");
    }
}
