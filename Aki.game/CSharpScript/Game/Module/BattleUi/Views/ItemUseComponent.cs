using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ItemUseComponent : GridProxyAbstract<bool>
{
	private enum EItemUseItem
	{
		PointSprite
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

	public override void Refresh(bool data, bool isSelected, int gridIndex)
	{
		SetSpriteVisible(data);
	}

	public void SetSpriteVisible(bool bVisible)
	{
		((UUIItem)GetSprite(0)).SetUIActive(bVisible);
	}
}
