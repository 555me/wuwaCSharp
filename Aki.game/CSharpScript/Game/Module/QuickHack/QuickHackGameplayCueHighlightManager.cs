using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackGameplayCueHighlightManager : QuickHackHighlightManager
{
	private Nullable Config;

	private readonly Dictionary<EntityHandle, List<int>> TargetToHighlightCueMap = new Dictionary<EntityHandle, List<int>>();

	private readonly Dictionary<EntityHandle, List<int>> OnScreenTargetToHighlightCueMap = new Dictionary<EntityHandle, List<int>>();

	public override void Init(QuickHackDevice config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		base.Init(config);
		Config = config;
	}

	public override void RefreshTargetsHighlight(IEnumerable<EntityHandle> lockTargets, IEnumerable<EntityHandle> onScreenTargets)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue)
		{
			IQuickHackHighlightPreProcessResult quickHackHighlightPreProcessResult = PreProcessSelectAndOnScreenTargets(lockTargets, onScreenTargets);
			HashSet<EntityHandle> newOnScreenTargetSet = quickHackHighlightPreProcessResult.NewOnScreenTargetSet;
			HashSet<EntityHandle> newLockTargetSet = quickHackHighlightPreProcessResult.NewLockTargetSet;
			QuickHackDevice value = Config.Value;
			if (value.OnScreenTargetGameplayCueIdsLength > 0)
			{
				value = Config.Value;
				RefreshTargetsGameplayCue(value.OnScreenTargetGameplayCueIdsIter(), newOnScreenTargetSet, OnScreenTargetToHighlightCueMap);
			}
			value = Config.Value;
			if (value.TargetGameplayCueIdsLength > 0)
			{
				value = Config.Value;
				RefreshTargetsGameplayCue(value.TargetGameplayCueIdsIter(), newLockTargetSet, TargetToHighlightCueMap);
			}
		}
	}

	private void RefreshTargetsGameplayCue(IEnumerable<long> cueIds, HashSet<EntityHandle> newTargetSet, Dictionary<EntityHandle, List<int>> currentTargetToCueMap)
	{
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (var (entityHandle2, list3) in currentTargetToCueMap)
		{
			if (newTargetSet.Remove(entityHandle2))
			{
				continue;
			}
			list.Add(entityHandle2);
			if (entityHandle2 == null || !entityHandle2.Valid)
			{
				continue;
			}
			BaseGameplayCueComponent component = ((Entity)entityHandle2.Entity).GetComponent<BaseGameplayCueComponent>();
			if (component == null)
			{
				continue;
			}
			foreach (int item in list3)
			{
				component.RemoveCueByHandle(item);
			}
		}
		foreach (EntityHandle item2 in list)
		{
			currentTargetToCueMap.Remove(item2);
		}
		foreach (EntityHandle item3 in newTargetSet)
		{
			if (item3 == null || !item3.Valid)
			{
				continue;
			}
			BaseGameplayCueComponent component2 = ((Entity)item3.Entity).GetComponent<BaseGameplayCueComponent>();
			if (component2 == null)
			{
				continue;
			}
			List<int> list4 = new List<int>();
			foreach (long cueId in cueIds)
			{
				int? num = component2?.AddCue(cueId);
				if (num.HasValue && num.Value > 0)
				{
					list4.Add(num.Value);
				}
			}
			if (list4.Count > 0)
			{
				currentTargetToCueMap[item3] = list4;
			}
		}
	}

	public override void RemoveAllHighlight()
	{
		ClearTargetsGameplayCue(TargetToHighlightCueMap);
		ClearTargetsGameplayCue(OnScreenTargetToHighlightCueMap);
	}

	private void ClearTargetsGameplayCue(Dictionary<EntityHandle, List<int>> targetToCueMap)
	{
		foreach (var (entityHandle2, list2) in targetToCueMap)
		{
			if (entityHandle2 == null || !entityHandle2.Valid)
			{
				continue;
			}
			BaseGameplayCueComponent component = ((Entity)entityHandle2.Entity).GetComponent<BaseGameplayCueComponent>();
			if (component == null)
			{
				continue;
			}
			foreach (int item in list2)
			{
				component.RemoveCueByHandle(item);
			}
		}
		targetToCueMap.Clear();
	}
}
