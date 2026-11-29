using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class HookPointUtils
{
	[StaticVariableRuleIgnore]
	private static (GrapplingHookPointComponent point, long portalPairId, bool portalA2B)[] s_HookPointSnapshot = Array.Empty<(GrapplingHookPointComponent, long, bool)>();

	public static bool HookPointEqual(HookPointInfo a, HookPointInfo b)
	{
		if (a.Point == b.Point && a.PortalPairId == b.PortalPairId)
		{
			return a.PortalA2B == b.PortalA2B;
		}
		return false;
	}

	public static Dictionary<GrapplingHookPointComponent, List<(long, bool)>> HookPointSetAdd(Dictionary<GrapplingHookPointComponent, List<(long, bool)>> container, HookPointInfo pointPathway)
	{
		return HookPointSetAdd(container, pointPathway.Point, pointPathway.PortalPairId, pointPathway.PortalA2B);
	}

	public static Dictionary<GrapplingHookPointComponent, List<(long, bool)>> HookPointSetAdd(Dictionary<GrapplingHookPointComponent, List<(long, bool)>> container, GrapplingHookPointComponent point, long portalPairId = 0L, bool portalA2B = true)
	{
		if (!container.TryGetValue(point, out List<(long, bool)> value))
		{
			value = (container[point] = new List<(long, bool)>());
		}
		else if (value.FindIndex(((long, bool) tuple) => (tuple.Item1 == portalPairId && tuple.Item2 == portalA2B) ? true : false) != -1)
		{
			return container;
		}
		value.Add((portalPairId, portalA2B));
		return container;
	}

	public static bool HookPointSetHas(Dictionary<GrapplingHookPointComponent, List<(long, bool)>> container, HookPointInfo pointPathway)
	{
		return HookPointSetHas(container, pointPathway.Point, pointPathway.PortalPairId, pointPathway.PortalA2B);
	}

	public static bool HookPointSetHas(Dictionary<GrapplingHookPointComponent, List<(long, bool)>> container, GrapplingHookPointComponent point, long portalPairId = 0L, bool portalA2B = true)
	{
		if (!container.TryGetValue(point, out List<(long, bool)> value))
		{
			return false;
		}
		return value.FindIndex(((long, bool) tuple) => (tuple.Item1 == portalPairId && tuple.Item2 == portalA2B) ? true : false) != -1;
	}

	public static bool HookPointSetDelete(Dictionary<GrapplingHookPointComponent, List<(long, bool)>> container, HookPointInfo pointPathway)
	{
		return HookPointSetDelete(container, pointPathway.Point, pointPathway.PortalPairId, pointPathway.PortalA2B);
	}

	public static bool HookPointSetDelete(Dictionary<GrapplingHookPointComponent, List<(long, bool)>> container, GrapplingHookPointComponent point, long portalPairId = 0L, bool portalA2B = true)
	{
		if (!container.TryGetValue(point, out List<(long, bool)> value))
		{
			return false;
		}
		int num = value.FindIndex(((long, bool) tuple) => (tuple.Item1 == portalPairId && tuple.Item2 == portalA2B) ? true : false);
		if (num != -1)
		{
			value.RemoveAt(num);
		}
		if (value.Count == 0)
		{
			container.Remove(point);
		}
		return num != -1;
	}

	public static void HookPointSetForEach(Dictionary<GrapplingHookPointComponent, List<(long, bool)>>? container, THookPointSetCallback callbackFn)
	{
		if (container == null)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<GrapplingHookPointComponent, List<(long, bool)>> item in container)
		{
			num += item.Value.Count;
		}
		if (num == 0)
		{
			return;
		}
		if (s_HookPointSnapshot.Length < num)
		{
			s_HookPointSnapshot = new (GrapplingHookPointComponent, long, bool)[num];
		}
		int num2 = 0;
		foreach (KeyValuePair<GrapplingHookPointComponent, List<(long, bool)>> item2 in container)
		{
			GrapplingHookPointComponent key = item2.Key;
			foreach (var item3 in item2.Value)
			{
				s_HookPointSnapshot[num2++] = (point: key, portalPairId: item3.Item1, portalA2B: item3.Item2);
			}
		}
		for (int i = 0; i < num; i++)
		{
			var (point, portalPairId, portalA2B) = s_HookPointSnapshot[i];
			callbackFn(point, portalPairId, portalA2B);
		}
	}
}
