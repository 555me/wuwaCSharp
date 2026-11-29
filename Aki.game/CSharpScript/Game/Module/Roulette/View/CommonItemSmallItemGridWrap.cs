using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roulette.View;

public class CommonItemSmallItemGridWrap : GridProxyAbstract<ItemRefreshData>
{
	public CommonItemSmallItemGrid? GridItem;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ItemRefreshData data, bool isSelected, int gridIndex)
	{
		GridItem.RefreshByConfigId(data.ItemId);
		GridItem.SetLockVisible(data.NeedLock);
		bool flag = data.Text != null;
		GridItem.SetBottomTextVisible(flag);
		if (flag)
		{
			GridItem.SetBottomText(data.Text);
		}
	}

	protected override void OnStart()
	{
		GridItem = new CommonItemSmallItemGrid();
		UUIItem item = GetItem(0);
		GridItem.Initialize(((UActorComponent)item).GetOwner());
	}

	protected override void OnBeforeDestroy()
	{
		GridItem.Destroy();
	}
}
