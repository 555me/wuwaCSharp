using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class MediumItemGridComposeTag : MediumItemGridComponent
{
	private class EChildType
	{
		public const int RootItem = 0;

		public const int LimitTimeItem = 1;

		public const int RefreshItem = 2;

		public const int BuffSprite = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ComposeItem";
	}

	protected override void OnRefresh(object? data)
	{
		if (data is CSharpScript.Game.Module.Common.MediumItemGrid.MediumItemGridComposeTag mediumItemGridComposeTag)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(mediumItemGridComposeTag.IsRefreshItem);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(mediumItemGridComposeTag.IsLimitTimeItem);
			}
			RefreshBuffIcon(mediumItemGridComposeTag.BuffItem);
			SetActive(mediumItemGridComposeTag.IsRefreshItem || mediumItemGridComposeTag.IsLimitTimeItem || mediumItemGridComposeTag.BuffItem != EMediumItemGridBuffType.None);
		}
	}

	protected void RefreshBuffIcon(EMediumItemGridBuffType buffIconType)
	{
		if (buffIconType == EMediumItemGridBuffType.None)
		{
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(true);
		}
		string text = null;
		MediumItemGridModel instance = MediumItemGridModel.Instance;
		switch (buffIconType)
		{
		case EMediumItemGridBuffType.Attack:
			text = instance.AttackBuffSpritePath;
			break;
		case EMediumItemGridBuffType.Defense:
			text = instance.DefenseBuffSpritePath;
			break;
		case EMediumItemGridBuffType.RestoreHealth:
			text = instance.RestoreHealthBuffSpritePath;
			break;
		case EMediumItemGridBuffType.Recharge:
			text = instance.RechargeBuffSpritePath;
			break;
		case EMediumItemGridBuffType.Resurrection:
			text = instance.ResurrectionBuffSpritePath;
			break;
		case EMediumItemGridBuffType.Explore:
			text = instance.ExploreBuffSpritePath;
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			UUISprite sprite3 = GetSprite(3);
			SetSpriteByPath(text, sprite3, setSize: false);
		}
	}
}
