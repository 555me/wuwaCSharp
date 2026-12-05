using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerPauseStarItem : GridProxyAbstract<bool>
{
	private static class EChildType
	{
		public const int SprOn = 0;

		public const int SprOff = 1;

		public const int SprNext = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite))
		};
	}

	public override void Refresh(bool isActive, bool isSelected, int gridIndex)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isActive);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(!isActive);
		}
		UUISprite? sprite3 = GetSprite(2);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(false);
		}
	}

	public override object GetKey(bool isActive, int displayIndex)
	{
		return displayIndex;
	}
}
