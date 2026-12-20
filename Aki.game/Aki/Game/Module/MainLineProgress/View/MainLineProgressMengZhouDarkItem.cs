using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressMengZhouDarkItem : MainLineProgressMengZhouChapterItem
{
	private enum EComponents
	{
		PnlNor,
		PnlFinish,
		TxtProgressNor,
		TxtProgressFinish,
		TxtTitleNor,
		TxtTitleFinish,
		ItemRedDot,
		BtnItem
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickChapter));
		BtnBindInfo = list2;
	}

	protected override void OnRefresh(MainLineProgressChapterItemData data)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!data.IsCompleted);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsCompleted);
		}
		RefreshText(4, 2, data);
		RefreshText(5, 3, data);
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(HasRedDot);
		}
	}
}
