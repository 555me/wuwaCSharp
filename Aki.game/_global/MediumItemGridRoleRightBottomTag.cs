using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class MediumItemGridRoleRightBottomTag : MediumItemGridComponent
{
	private class EChildType
	{
		public const int ItemRecommend = 0;

		public const int ItemTrial = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemTeanTag";
	}

	protected override void OnRefresh(object? obj)
	{
		if (obj is MediumRoleRightBottomTag mediumRoleRightBottomTag)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(mediumRoleRightBottomTag.IsRecommendRole);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(mediumRoleRightBottomTag.IsTrialRole);
			}
			SetActive(mediumRoleRightBottomTag.IsRecommendRole || mediumRoleRightBottomTag.IsTrialRole);
		}
	}
}
