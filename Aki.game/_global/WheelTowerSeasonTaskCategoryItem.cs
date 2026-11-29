using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class WheelTowerSeasonTaskCategoryItem : SyncGridProxyAbstract<ETaskCategory>
{
	private ETaskCategory Category;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ETaskCategory data)
	{
		Category = data;
		string textStringId = ((data == ETaskCategory.Cycle) ? "NewTower_LoopTask" : "NewTower_ChallengeTask");
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId);
		bool flag = data == ETaskCategory.Cycle;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			RefreshCycleTime();
		}
	}

	public void OnTick()
	{
		if (Category == ETaskCategory.Cycle)
		{
			RefreshCycleTime();
		}
	}

	private void RefreshCycleTime()
	{
		string cycleEndRemainTime = WheelTowerModel.Instance.GetCycleEndRemainTime();
		if (string.IsNullOrEmpty(cycleEndRemainTime))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "WheelTower_SeasonTask_Doing");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "WheelTower_SeasonTask_ResetTime", new _003C_003Ez__ReadOnlySingleElementList<object>(cycleEndRemainTime));
		}
	}
}
