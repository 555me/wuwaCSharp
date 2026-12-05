using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class RoleGroupTitleItem : SyncGridProxyAbstract<RoleGroupTitleData_Data>
{
	private class ETitleComp
	{
		public const int TxtTitle = 0;

		public const int UiItemEmpty = 3;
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
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(RoleGroupTitleData_Data data)
	{
		if (data.IsEmpty)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			return;
		}
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TitleTextId, new _003C_003Ez__ReadOnlySingleElementList<object>(data.TitleParam));
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}
}
