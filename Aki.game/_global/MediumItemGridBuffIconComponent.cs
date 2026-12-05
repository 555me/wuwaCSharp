using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class MediumItemGridBuffIconComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int BuffTypeSprite = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemType";
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is EMediumItemGridBuffType eMediumItemGridBuffType))
		{
			SetActive(visibility: false);
			return;
		}
		string text = null;
		MediumItemGridModel instance = MediumItemGridModel.Instance;
		switch (eMediumItemGridBuffType)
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
		if (string.IsNullOrEmpty(text))
		{
			SetActive(visibility: false);
			return;
		}
		UUISprite sprite = GetSprite(0);
		SetSpriteByPath(text, sprite, setSize: false);
		SetActive(visibility: true);
	}
}
