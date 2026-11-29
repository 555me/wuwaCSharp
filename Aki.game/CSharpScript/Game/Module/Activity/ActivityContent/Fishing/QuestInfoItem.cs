using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class QuestInfoItem : GridProxyAbstract<IFishingDockQuestChildItemData>
{
	private class EListComponent
	{
		public const int TxtInfo = 0;

		public const int TxtCount = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IFishingDockQuestChildItemData data, bool isSelected, int gridIndex)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.DesText, new _003C_003Ez__ReadOnlySingleElementList<object>(data.MaxCount));
		UUIText text = GetText(1);
		bool flag = data.CurrentCount >= data.MaxCount;
		text.SetText($"({Math.Min(data.CurrentCount, data.MaxCount)}/{data.MaxCount})", true);
		bool flag2 = flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
	}
}
