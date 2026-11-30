using RimWorld;
using RimWorld.Planet;
using Verse;

namespace VanillaGravshipExpanded2
{
	public class MapParent_GravshipHusk : SpaceMapParent, IExpirableWorldObject
	{
		private int expireAtTicks = -1;

		public int ExpireAtTicks
		{
			get
			{
				return expireAtTicks;
			}
			set
			{
				expireAtTicks = value;
			}
		}

		public override void TickInterval(int delta)
		{
			base.TickInterval(delta);
			if (expireAtTicks >= 0 && HasMap is false && GenTicks.TicksGame >= expireAtTicks)
			{
				Destroy();
			}
		}

		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Values.Look(ref expireAtTicks, "expireAtTicks", -1);
		}
	}
}
