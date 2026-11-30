using System.Linq;
using RimWorld;
using VEF.Storyteller;
using Verse;
using System.Collections.Generic;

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
			if (TryFindPad(inner, r => AllSpace(r, map) && TouchesWalkable(r, map), out var pad)
				|| TryFindPad(inner, r => AllSpace(r, map), out pad)
				|| TryFindPad(inner, r => r.Cells.All(c => c.GetEdifice(map) is null && (c.GetTerrain(map) == TerrainDefOf.Space || c.Standable(map))), out pad))
			{
				foreach (var c in pad.Cells)
				{
					if (c.GetTerrain(map) == TerrainDefOf.Space)
					{
						map.terrainGrid.SetTerrain(c, InternalDefOf.VGE_AncientSubstructure);
					}
				}
				if (!TouchesWalkable(pad, map) && !TryLayWalkway(map, inner, pad))
				{
					Log.Warning($"[VGE2] No walkable ground reachable from the shuttle landing pad at {pad} on {map}.");
				}
				return;
			}
			Log.Warning($"[VGE2] No room for a shuttle landing pad on {map}.");
		}

		private bool TryFindPad(CellRect inner, System.Predicate<CellRect> validator, out CellRect pad)
		{
			foreach (var cell in inner.Cells.InRandomOrder())
			{
				pad = new CellRect(cell.x, cell.z, ShuttlePadWidth, ShuttlePadHeight);
				if (pad.FullyContainedWithin(inner) && validator(pad))
				{
					return true;
				}
			}
			pad = default;
			return false;
		}

		private static bool AllSpace(CellRect pad, Map map) => pad.Cells.All(c => c.GetTerrain(map) == TerrainDefOf.Space);

		private static bool TouchesWalkable(CellRect pad, Map map) => pad.EdgeCells.Any(c => HasWalkableNeighborOutsidePad(c, map, pad));

		private bool TryLayWalkway(Map map, CellRect inner, CellRect pad)
		{
			Dictionary<IntVec3, IntVec3> parents = [];
			Queue<IntVec3> queue = [];
			foreach (var c in pad.EdgeCells)
			{
				parents[c] = IntVec3.Invalid;
				queue.Enqueue(c);
			}
			while (queue.Count > 0)
			{
				var current = queue.Dequeue();
				for (var i = 0; i < 4; i++)
				{
					var next = current + GenAdj.CardinalDirections[i];
					if (!inner.Contains(next) || pad.Contains(next) || parents.ContainsKey(next))
					{
						continue;
					}
					if (next.Walkable(map) && next.GetEdifice(map) is null)
					{
						for (var c = current; c.IsValid && !pad.Contains(c); c = parents[c])
						{
							map.terrainGrid.SetTerrain(c, InternalDefOf.VGE_AncientSubstructure);
						}
						return true;
					}
					if (next.GetTerrain(map) == TerrainDefOf.Space && next.GetEdifice(map) is null)
					{
						parents[next] = current;
						queue.Enqueue(next);
					}
				}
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
