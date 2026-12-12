using UnityEngine;
using Verse;

namespace Lilly.PawnLoadRecovery
{
    public sealed class PawnLoadRecoverySettings : ModSettings
    {
        public bool repairMissingSocialReferences = true;
        public bool removeInvalidSocialMemories = true;
        public bool clearMissingThinkNodeLinks = true;
        public bool repairAppearanceDefaults = true;
        public bool repairMissingApparelContainer = true;
        public bool refreshPawnGraphics = true;

        public bool ignoreMissingBattleLogPawnReferences = true;
        public bool disableBattleLogRecording = false;
        public bool ignoreMissingLookTargetThingReferences = true;

        public bool skipBattleLogHistoryOnLoad = false;
        public bool skipPawnRelationshipsOnLoad = false;
        public bool skipPawnMemoriesOnLoad = false;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref repairMissingSocialReferences, "repairMissingSocialReferences", true);
            Scribe_Values.Look(ref removeInvalidSocialMemories, "removeInvalidSocialMemories", true);
            Scribe_Values.Look(ref clearMissingThinkNodeLinks, "clearMissingThinkNodeLinks", true);
            Scribe_Values.Look(ref repairAppearanceDefaults, "repairAppearanceDefaults", true);
            Scribe_Values.Look(ref repairMissingApparelContainer, "repairMissingApparelContainer", true);
            Scribe_Values.Look(ref refreshPawnGraphics, "refreshPawnGraphics", true);

            Scribe_Values.Look(ref ignoreMissingBattleLogPawnReferences, "ignoreMissingBattleLogPawnReferences", true);
            Scribe_Values.Look(ref disableBattleLogRecording, "disableBattleLogRecording", false);
            Scribe_Values.Look(ref ignoreMissingLookTargetThingReferences, "ignoreMissingLookTargetThingReferences", true);

            Scribe_Values.Look(ref skipBattleLogHistoryOnLoad, "skipBattleLogHistoryOnLoad", false);
            Scribe_Values.Look(ref skipPawnRelationshipsOnLoad, "skipPawnRelationshipsOnLoad", false);
            Scribe_Values.Look(ref skipPawnMemoriesOnLoad, "skipPawnMemoriesOnLoad", false);
            base.ExposeData();
        }

        public void DoWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label("Missing-reference recovery");
            listing.CheckboxLabeled(
                "Ignore unresolved Pawn references in BattleLogEntry records",
                ref ignoreMissingBattleLogPawnReferences,
                "Applies to all BattleLogEntry_* types, including entries added by other mods.");
            listing.CheckboxLabeled(
                "Treat missing social-memory Pawn references as null",
                ref repairMissingSocialReferences,
                "Only applies while loading Thought_Memory records. Other Pawn references are not changed.");
            listing.CheckboxLabeled(
                "Ignore missing Thing references in LookTargets",
                ref ignoreMissingLookTargetThingReferences,
                "Treats missing saved targets as invalid and removes invalid entries after cross-reference resolution.");

            listing.Gap(8f);
            listing.Label("Selective save-data loading");
            listing.Label("These options discard the selected saved data from the current load. Back up the save first. The discarded data will not return when you save.");
            listing.CheckboxLabeled(
                "Do not load battle history",
                ref skipBattleLogHistoryOnLoad,
                "Skips BattleLog history and clears Pawn active-battle links. New battle logs can still be recorded unless disabled below.");
            listing.CheckboxLabeled(
                "Do not load Pawn relationships",
                ref skipPawnRelationshipsOnLoad,
                "Skips Pawn direct and virtual relations, the global RelationshipRecords archive, pregnancy-approach links, and reverse relation caches.");
            listing.CheckboxLabeled(
                "Do not load Pawn memories",
                ref skipPawnMemoriesOnLoad,
                "Skips all Thought_Memory entries, including social memories and mood-related memories.");

            listing.Gap(8f);
            listing.Label("Additional recovery");
            listing.CheckboxLabeled(
                "Remove social memories whose other Pawn is missing",
                ref removeInvalidSocialMemories,
                "Removes only Thought_MemorySocial records that have no resolved other Pawn after loading. Not used when all memories are skipped.");
            listing.CheckboxLabeled(
                "Clear stale job think-node links",
                ref clearMissingThinkNodeLinks,
                "Clears only the saved job-giver node key when that node no longer exists in the current ThinkTree. It does not delete the job.");
            listing.CheckboxLabeled(
                "Repair missing Pawn appearance defaults",
                ref repairAppearanceDefaults,
                "Fills a missing body type using the Pawn's gender. Vanilla remains responsible for its normal HairDef and HeadTypeDef fallback.");
            listing.CheckboxLabeled(
                "Recreate a missing apparel container",
                ref repairMissingApparelContainer,
                "Creates an empty apparel owner only when the tracker has no owner. It cannot recreate apparel objects missing from the save.");
            listing.CheckboxLabeled(
                "Refresh Pawn graphics after repairs",
                ref refreshPawnGraphics,
                "Marks the Pawn renderer graphics dirty after a recovery change.");

            listing.Gap(8f);
            listing.Label("Battle log recording");
            listing.CheckboxLabeled(
                "Disable recording new battle logs",
                ref disableBattleLogRecording,
                "Prevents BattleLog.Add from adding new entries. Existing battle history is preserved unless the skip-history option above is enabled.");

            listing.End();
            Write();
        }
    }
}
