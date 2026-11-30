using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace VanillaGravshipExpanded2;

[HarmonyPatch(typeof(PowerNet), nameof(PowerNet.DistributeEnergyAmongBatteries))]
public static class PowerNet_DistributeEnergyAmongBatteries_Patch
{
	private static readonly List<CompPower_InputOnlyBattery> scratch = [];

	private static void Prefix(PowerNet __instance, ref float energy)
	{
		if (energy <= 0f)
			return;

		var batteries = VGE2_MapComponent.GetCompFast(__instance.Map).unchargedBatteries;
		if (batteries.Count == 0)
			return;

		scratch.Clear();
		for (var i = 0; i < batteries.Count; i++)
		{
			if (batteries[i].PowerNet == __instance && batteries[i].AmountCanAccept > 0f)
			{
				scratch.Add(batteries[i]);
			}
		}

		if (scratch.Count == 0)
			return;

		scratch.Shuffle();

		var tries = 0;
		do
		{
			tries++;
			// Too many attempts, break
			if (tries > 10000)
			{
				Log.Error("Too many iterations");
				break;
			}

			var minAmount = float.MaxValue;
			foreach (var item in scratch) minAmount = Mathf.Min(minAmount, item.AmountCanAccept);

			if (energy >= minAmount * scratch.Count)
			{
				for (var i = scratch.Count - 1; i >= 0; i--)
				{
					var amountCanAccept = scratch[i].AmountCanAccept;
					scratch[i].AddEnergy(minAmount);
					energy -= minAmount;
					if (amountCanAccept == minAmount)
					{
						scratch.RemoveAt(i);
					}
				}
				continue;
			}

			var addPerBattery = energy / scratch.Count;
			for (var i = 0; i < scratch.Count; i++)
			{
				scratch[i].AddEnergy(addPerBattery);
			}
			energy = 0f;
			break;
		}
		while (energy >= 0.0005f && scratch.Count > 0);

		scratch.Clear();
	}
}