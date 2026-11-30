using System;
using HarmonyLib;
using RimWorld;
using Verse;
using VanillaGravshipExpanded;

namespace VanillaGravshipExpanded2
{
	[HarmonyPatch(typeof(SectionLayer_GravshipHull), nameof(SectionLayer_GravshipHull.ShouldDrawCornerPiece))]
	public static class SectionLayer_GravshipHull_ShouldDrawCornerPiece_Patch
	{
		public static void Postfix(IntVec3 pos, Map map, TerrainGrid terrGrid, ref bool __result, ref SectionLayer_GravshipHull.CornerType cornerType)
		{
			if (__result)
			{
				var terrainDef = terrGrid.FoundationAt(pos) ?? terrGrid.TerrainAt(pos);
				if (terrainDef != null && terrainDef.GetModExtension<SubstructureEdgeGraphicsExtension>()?.renderAsSubstructure == true)
				{
					__result = false;
				}
			}

			else if (SectionLayer_SubstructureProps_Regenerate_ArmorCorners_Patch.inRegenerate
				&& SectionLayer_GravshipArmorHull.ShouldDrawCornerPiece(pos, map, terrGrid, out var armorCornerType, out _))
			{
				cornerType = (SectionLayer_GravshipHull.CornerType)armorCornerType;
			}
		}
	}

	[HarmonyPatch(typeof(SectionLayer_SubstructureProps), nameof(SectionLayer_SubstructureProps.Regenerate))]
	public static class SectionLayer_SubstructureProps_Regenerate_ArmorCorners_Patch
	{
		public static bool inRegenerate;

		public static void Prefix() => inRegenerate = true;

		public static Exception Finalizer(Exception __exception)
		{
			inRegenerate = false;
			return __exception;
		}
	}
}
