using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class GolemHackingLevelDetailToggleHard : GolemHackingLevelDetailToggle
{
	public GolemHackingLevelDetailToggleHard(int levelId)
		: base(levelId)
	{
		IsHard = true;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override bool RefreshState(bool needAnim = false)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		GolemHackingActivityData activityData = GolemHackingController.Instance.GetActivityData();
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(activityData.CheckLevelRedDot(LevelId));
		}
		GolemHackingLevelInfo levelInfo = activityData.GetLevelInfo(LevelId);
		bool flag = (int)levelInfo.State == 2;
		bool uIActive = (int)levelInfo.State == 0;
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive);
		}
		return flag;
	}
}
