using HarmonyLib;
using Verse;

namespace Lilly.PawnLoadRecovery
{
    public sealed class PawnLoadRecoveryMod : Mod
    {
        internal static PawnLoadRecoverySettings Settings;

        public PawnLoadRecoveryMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<PawnLoadRecoverySettings>();
            new Harmony("Lilly.PawnLoadRecovery").PatchAll();
        }

        public override string SettingsCategory()
        {
            return "LillyPawnLoadRecovery.SettingsCategory".Translate();
        }

        public override void DoSettingsWindowContents(UnityEngine.Rect inRect)
        {
            Settings.DoWindowContents(inRect);
        }
    }
}
