using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameTaskGroupTabs : UiPanelBase
{
	private class EComponents
	{
		public const int TabLayout = 0;

		public const int TabTemplate = 1;
	}

	private GenericLayout<DiceGameTaskGroupTabItem, DiceGameTaskGroupTabData>? Tabs;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(0);
		Func<DiceGameTaskGroupTabItem> gridProxyCreateFunction = () => new DiceGameTaskGroupTabItem();
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Tabs = new GenericLayout<DiceGameTaskGroupTabItem, DiceGameTaskGroupTabData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	internal void Refresh(IReadOnlyList<ActivityBpTaskGroupConfig> groups, int selectedGroupId, ActivityBpData? bpData, IReadOnlyList<ActivityBpTaskConfig> tasks, Action<int> onSelect)
	{
		List<DiceGameTaskGroupTabData> list = new List<DiceGameTaskGroupTabData>(groups.Count);
		int selectedIndex = 0;
		for (int i = 0; i < groups.Count; i++)
		{
			ActivityBpTaskGroupConfig activityBpTaskGroupConfig = groups[i];
			if (activityBpTaskGroupConfig.Id == selectedGroupId)
			{
				selectedIndex = i;
			}
			bool hasRedDot = HasClaimableTask(activityBpTaskGroupConfig.Id, bpData, tasks);
			list.Add(new DiceGameTaskGroupTabData(activityBpTaskGroupConfig.Id, activityBpTaskGroupConfig.TypeName, hasRedDot, onSelect));
		}
		Tabs?.RefreshByData(list, () =>
		{
			Tabs?.SelectGridProxy(selectedIndex);
		});
	}

	protected override void OnBeforeDestroy()
	{
		Tabs?.ClearChildren();
		Tabs = null;
	}

	private static bool HasClaimableTask(int groupId, ActivityBpData? bpData, IReadOnlyList<ActivityBpTaskConfig> tasks)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		if (bpData == null)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ActivityBpTaskConfig task in tasks)
		{
			if (task.GroupId == groupId)
			{
				hashSet.Add(task.Id);
			}
		}
		foreach (ActivityBpTaskSnapshot task2 in bpData.Tasks)
		{
			if (hashSet.Contains(task2.Id) && (int)task2.Status == 1)
			{
				return true;
			}
		}
		return false;
	}
}
