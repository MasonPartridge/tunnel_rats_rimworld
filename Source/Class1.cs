using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace SudoNoun.Tunnelrat
{
    [StaticConstructorOnStartup]
    public static class HarmonyInit
    {
        static HarmonyInit()
        {
            var harmony = new Harmony("sudonoun.tunnelrat");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(HealthUtility), "AdjustSeverity")]
    public static class Patch_BlockOverdoseGiver
    {
        static bool Prefix(Pawn pawn, HediffDef hdDef, float sevOffset)
        {
            //Log.Message($"ATTEMPTING: {hdDef.defName}");
            //Log.Message($"AegisynHigh: {pawn.health.hediffSet.HasHediff(HediffDef.Named("AegisynHigh"))}");
            //Log.Message($"IsOverdose(hediff): {IsOverdose(hdDef)}");
            if (pawn == null || hdDef == null)
                return true;

            if (!pawn.health.hediffSet.HasHediff(HediffDef.Named("AegisynHigh")))
                return true;

            if (IsOverdose(hdDef))
                return false;

            return true;
        }

        static bool IsOverdose(HediffDef def)
        {
            return def.defName.Contains("DrugOverdose")
                || def.tags?.Contains("Overdose") == true;
        }
    }

    [HarmonyPatch(typeof(CoverUtility), "CalculateOverallBlockChance")]
    public static class Patch_CoverGeneBonus
    {
        static readonly GeneDef CoverExpertGene =
            DefDatabase<GeneDef>.GetNamedSilentFail("TR_CoverExpert");

        static void Postfix(LocalTargetInfo target, ref float __result)
        {
            Pawn pawn = target.Pawn;
            if (pawn == null)
                return;

            if (CoverExpertGene == null)
                return;

            if (pawn.genes?.HasActiveGene(CoverExpertGene) == true)
            {
                __result = Mathf.Min(__result * 1.2f, 1f);
            }
        }
    }
}