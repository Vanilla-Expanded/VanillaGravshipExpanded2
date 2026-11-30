using RimWorld;
using VEF.Storyteller;
using Verse;

namespace VanillaGravshipExpanded2
{
	public class GenStep_GravshipHusk : GenStep_GravshipWreck
	{
        public override int SeedPart => 1634184427;

		protected override void GenerateWreck(Map map, GenStepParams parms)
		{
			StructureSetGenerator.Generate(map, structureSetDef, Faction.OfAncients);
		}
	}
}
