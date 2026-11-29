using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public class DropCatchRewardStarItem : GridProxyAbstract<bool>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite))
		};
	}

	public override void Refresh(bool visible, bool isSelected, int gridIndex)
	{
		((UUIItem)GetSprite(0)).SetUIActive(true);
		((UUIItem)GetSprite(1)).SetUIActive(visible);
	}
}
