using System.Collections.Generic;
using System.Linq;
using RimWorld;
using VanillaGravshipExpanded;
using VEF;
using VEF.Things;
using Verse;
using Verse.AI;

namespace VanillaGravshipExpanded2;

public class JobGiver_AIFightFires : ThinkNode_JobGiver
{
    public float maxDist = 30f;

    public override Job TryGiveJob(Pawn pawn)
    {
        if (pawn.WorkTagIsDisabled(WorkTags.Firefighting))
            return null;

        var closestFire = pawn.Map.listerThings.ThingsOfDef(ThingDefOf.Fire)
            // Order by closest first (use squared distance since it works here, and is faster since we skip sqrt call)
            .OrderBy(x => pawn.Position.DistanceToSquared(x.Position))
            // Grab the first valid building matching our conditions
            .FirstOrDefault(x => (((AttachableThing)x).parent is not Pawn p || (p.Downed && p.Faction == pawn.Faction)) && pawn.CanReserve(x) && pawn.CanReach(x, PathEndMode.Touch, Danger.Deadly));;
        JobDef closestFireJobDef = null;
        var closestFireDistSquared = float.MaxValue;
        if (closestFire != null)
        {
            closestFireJobDef = JobDefOf.BeatFire;
            closestFireDistSquared = pawn.Position.DistanceToSquared(closestFire.Position);
        }

        var fireDefs = DefDatabase<CustomFireDef>.AllDefsListForReading;
        for (var i = 0; i < fireDefs.Count; i++)
        {
            var fire = pawn.Map.listerThings.ThingsOfDef(fireDefs[i])
                // Order by closest first (use squared distance since it works here, and is faster since we skip sqrt call)
                .OrderBy(x => pawn.Position.DistanceToSquared(x.Position))
                // Grab the first valid building matching our conditions
                .FirstOrDefault(x => (((AttachableThing)x).parent is not Pawn p || (p.Downed && p.Faction == pawn.Faction)) && pawn.CanReserve(x) && pawn.CanReach(x, PathEndMode.Touch, Danger.Deadly));

            if (fire != null)
            {
                var distSquared = pawn.Position.DistanceToSquared(fire.Position);
                if (distSquared < closestFireDistSquared && distSquared <= maxDist * maxDist)
                {
                    closestFire = fire;
                    closestFireJobDef = ((CustomFire)fire).Def.beatFireJobDef;
                    closestFireDistSquared = distSquared;
                }
            }
        }

        if (closestFire == null || closestFireJobDef == null)
            return null;
        return JobMaker.MakeJob(closestFireJobDef, closestFire);
    }

    public override ThinkNode DeepCopy(bool resolve = true)
    {
        var node = (JobGiver_AIFightFires)base.DeepCopy(resolve);
        node.maxDist = maxDist;
        return node;
    }
}