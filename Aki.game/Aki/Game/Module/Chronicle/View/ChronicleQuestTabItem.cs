using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestTabItem : CommonTabItem
{
	private enum EChildType
	{
		Icon,
		Toggle,
		RedDot,
		IconTransition,
		SubIcon,
		Name
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggleSpriteTransition));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		base.OnRefresh(data, isSelected, gridIndex);
		((UUIItem)GetSprite(0)).SetUIActive(!string.IsNullOrEmpty(data.Data?.GetIcon()));
		((UUIItem)GetSprite(4)).SetUIActive(false);
		CommonTabTitleData tabItemTitleData = data.Data.GetTabItemTitleData();
		LguiUtil.Instance.SetLocalTextNew(GetText(5), tabItemTitleData.TextId, tabItemTitleData.Args);
	}
}
