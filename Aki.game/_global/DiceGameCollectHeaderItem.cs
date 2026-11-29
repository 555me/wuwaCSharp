using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameCollectHeaderItem : SyncGridProxyAbstract<DiceGameCollectHeaderData>
{
	private enum EComponents
	{
		TitleText,
		CountText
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

	public override void Refresh(DiceGameCollectHeaderData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TitleKey);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "PrefabTextItem_1090321532_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.UnlockedCount, data.TotalCount }));
	}
}
