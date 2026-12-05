using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingDockQuestChildItem : GridProxyAbstract<IFishingDockQuestChildItemData>
{
	private class EComponentDefine
	{
		public const int TargetText = 0;

		public const int TargetCountText = 1;

		public const int FinishItem = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUIItem)GetText(1)).SetUIActive(true);
	}

	public override void Refresh(IFishingDockQuestChildItemData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.DesText, new _003C_003Ez__ReadOnlySingleElementList<object>(data.MaxCount));
		GetText(1).SetText("(" + Math.Min(data.CurrentCount, data.MaxCount) + "/" + data.MaxCount + ")", true);
		GetItem(2).SetUIActive(data.CurrentCount >= data.MaxCount);
		((UUIItem)GetText(1)).useChangeColor = data.CurrentCount >= data.MaxCount;
		((UUIItem)GetText(0)).useChangeColor = data.CurrentCount >= data.MaxCount;
	}
}
