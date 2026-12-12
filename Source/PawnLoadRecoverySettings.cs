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

            listing.Label("LillyPawnLoadRecovery.Section.MissingReferenceRecovery".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.IgnoreMissingBattleLogPawnReferences".Translate(), ref ignoreMissingBattleLogPawnReferences, "LillyPawnLoadRecovery.Tooltip.IgnoreMissingBattleLogPawnReferences".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.RepairMissingSocialReferences".Translate(), ref repairMissingSocialReferences, "LillyPawnLoadRecovery.Tooltip.RepairMissingSocialReferences".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.IgnoreMissingLookTargetThingReferences".Translate(), ref ignoreMissingLookTargetThingReferences, "LillyPawnLoadRecovery.Tooltip.IgnoreMissingLookTargetThingReferences".Translate());

            listing.Gap(8f);
            listing.Label("LillyPawnLoadRecovery.Section.SelectiveSaveDataLoading".Translate());
            listing.Label("LillyPawnLoadRecovery.Warning.SelectiveSaveDataLoading".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.SkipBattleLogHistoryOnLoad".Translate(), ref skipBattleLogHistoryOnLoad, "LillyPawnLoadRecovery.Tooltip.SkipBattleLogHistoryOnLoad".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.SkipPawnRelationshipsOnLoad".Translate(), ref skipPawnRelationshipsOnLoad, "LillyPawnLoadRecovery.Tooltip.SkipPawnRelationshipsOnLoad".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.SkipPawnMemoriesOnLoad".Translate(), ref skipPawnMemoriesOnLoad, "LillyPawnLoadRecovery.Tooltip.SkipPawnMemoriesOnLoad".Translate());

            listing.Gap(8f);
            listing.Label("LillyPawnLoadRecovery.Section.AdditionalRecovery".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.RemoveInvalidSocialMemories".Translate(), ref removeInvalidSocialMemories, "LillyPawnLoadRecovery.Tooltip.RemoveInvalidSocialMemories".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.ClearMissingThinkNodeLinks".Translate(), ref clearMissingThinkNodeLinks, "LillyPawnLoadRecovery.Tooltip.ClearMissingThinkNodeLinks".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.RepairAppearanceDefaults".Translate(), ref repairAppearanceDefaults, "LillyPawnLoadRecovery.Tooltip.RepairAppearanceDefaults".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.RepairMissingApparelContainer".Translate(), ref repairMissingApparelContainer, "LillyPawnLoadRecovery.Tooltip.RepairMissingApparelContainer".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.RefreshPawnGraphics".Translate(), ref refreshPawnGraphics, "LillyPawnLoadRecovery.Tooltip.RefreshPawnGraphics".Translate());

            listing.Gap(8f);
            listing.Label("LillyPawnLoadRecovery.Section.BattleLogRecording".Translate());
            listing.CheckboxLabeled("LillyPawnLoadRecovery.Option.DisableBattleLogRecording".Translate(), ref disableBattleLogRecording, "LillyPawnLoadRecovery.Tooltip.DisableBattleLogRecording".Translate());

            listing.End();
            Write();
        }
    }
}
