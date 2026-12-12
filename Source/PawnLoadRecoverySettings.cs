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

        public override void ExposeData()
        {
            Scribe_Values.Look(ref repairMissingSocialReferences, "repairMissingSocialReferences", true);
            Scribe_Values.Look(ref removeInvalidSocialMemories, "removeInvalidSocialMemories", true);
            Scribe_Values.Look(ref clearMissingThinkNodeLinks, "clearMissingThinkNodeLinks", true);
            Scribe_Values.Look(ref repairAppearanceDefaults, "repairAppearanceDefaults", true);
            Scribe_Values.Look(ref repairMissingApparelContainer, "repairMissingApparelContainer", true);
            Scribe_Values.Look(ref refreshPawnGraphics, "refreshPawnGraphics", true);
            base.ExposeData();
        }

        public void DoWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label("Reference and job recovery");
            listing.CheckboxLabeled(
                "Treat missing social-memory Pawn references as null",
                ref repairMissingSocialReferences,
                "Only applies while loading Thought_Memory records. Other Pawn references are not changed.");
            listing.CheckboxLabeled(
                "Remove social memories whose other Pawn is missing",
                ref removeInvalidSocialMemories,
                "Removes only Thought_MemorySocial records that have no resolved other Pawn after loading.");
            listing.CheckboxLabeled(
                "Clear stale job think-node links",
                ref clearMissingThinkNodeLinks,
                "Clears only the saved job-giver node key when that node no longer exists in the current ThinkTree. It does not delete the job.");

            listing.Gap(8f);
            listing.Label("Pawn appearance and apparel recovery");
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

            listing.End();
            Write();
        }
    }
}
