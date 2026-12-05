using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridLvAndStarComponent : MediumItemGridComponent
{
	private class EInfoDefine
	{
		public const int TxtLevel = 0;

		public const int StarLayout = 1;

		public const int Star = 2;

		public const int TxtStar = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRoleInfo";
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is IMediumLevelAndStar mediumLevelAndStar))
		{
			SetActive(visibility: false);
			return;
		}
		SetLevel(mediumLevelAndStar.Level);
		SetStar(mediumLevelAndStar.Star);
		SetActive(visibility: true);
	}

	public void SetLevel(int? level)
	{
		((UUIItem)GetText(0)).SetUIActive(level.HasValue);
		if (level.HasValue)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "Text_LevelShow_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
		}
	}

	public void SetStar(int? star)
	{
		GetItem(1).SetUIActive(star.HasValue);
		if (star.HasValue)
		{
			GetText(3).SetText(star.ToString(), true);
		}
	}
}
