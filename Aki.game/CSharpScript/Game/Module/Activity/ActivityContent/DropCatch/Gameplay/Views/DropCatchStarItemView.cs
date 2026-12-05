using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchStarItemView : GridProxyAbstract<bool>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite))
		};
	}

	public override void Refresh(bool data, bool isSelected, int gridIndex)
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data);
		}
	}

	public void Refresh(bool isActive)
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isActive);
		}
	}
}
