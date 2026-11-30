using System.Linq;
using RimWorld;
using VEF.Storyteller;
using Verse;

namespace VanillaGravshipExpanded2
{
	public abstract class GenStep_GravshipWreck : GenStep_SpaceEncounter
	{
		public StructureSetDef structureSetDef;

		private const int ShuttlePadWidth = 7;
		private const int ShuttlePadHeight = 5;

		protected override void GenerateSpaceMap(Map map, GenStepParams parms)
		{
			map.OrbitalDebris = InternalDefOf.VGE_GravshipDebris;
			GenerateWreck(map, parms);
			StampShuttleLandingPad(map);
		}

		protected abstract void GenerateWreck(Map map, GenStepParams parms);

		private void StampShuttleLandingPad(Map map)
		{
			var inner = new CellRect(2, 2, map.Size.x - 4, map.Size.z - 4);
			if (!TryStampShuttleLandingPad(map, inner, needsWalkableNeighbor: true))
			{
				TryStampShuttleLandingPad(map, inner, needsWalkableNeighbor: false);
			}
		}

		private bool TryStampShuttleLandingPad(Map map, CellRect inner, bool needsWalkableNeighbor)
		{
			foreach (var cell in map.AllCells.InRandomOrder())
			{
				var pad = new CellRect(cell.x, cell.z, ShuttlePadWidth, ShuttlePadHeight);
				if (!pad.FullyContainedWithin(inner) || !pad.Cells.All(c => c.GetTerrain(map) == TerrainDefOf.Space))
				{
					continue;
				}
				if (needsWalkableNeighbor && !pad.Cells.Any(c => HasWalkableNeighborOutsidePad(c, map, pad)))
				{
					continue;
				}
				foreach (var c in pad.Cells)
				{
					map.terrainGrid.SetTerrain(c, InternalDefOf.VGE_AncientSubstructure);
				}
				return true;
			}
			return false;
		}

		private static bool HasWalkableNeighborOutsidePad(IntVec3 c, Map map, CellRect pad)
		{
			for (var i = 0; i < 8; i++)
			{
				var neighbor = c + GenAdj.AdjacentCells[i];
				if (!pad.Contains(neighbor) && neighbor.InBounds(map) && neighbor.Walkable(map) && neighbor.GetEdifice(map) is null)
				{
					return true;
				}
			}
			return false;
		}
	}
}
