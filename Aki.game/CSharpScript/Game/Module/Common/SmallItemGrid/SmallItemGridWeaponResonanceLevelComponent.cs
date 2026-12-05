using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.SmallItemGrid;

public class SmallItemGridWeaponResonanceLevelComponent : SmallItemGridComponent
{
	private enum EChildType
	{
		LevelText
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRoleDevRank";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}

	protected override void OnRefresh(object? level)
	{
		if (!(level is int num))
		{
			SetActive(visibility: false);
			return;
		}
		SetActive(visibility: true);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
	}
}
