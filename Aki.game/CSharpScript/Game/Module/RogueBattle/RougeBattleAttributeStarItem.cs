using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RougeBattleAttributeStarItem : GridProxyAbstract<bool>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	public override void Refresh(bool data, bool isSelected, int gridIndex)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(data);
		}
	}
}
