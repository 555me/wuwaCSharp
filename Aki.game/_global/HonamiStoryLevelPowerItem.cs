using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryLevelPowerItem : UiPanelBase
{
	private enum EPower
	{
		Txt,
		SpriteNumBg,
		SpriteLevelIcon,
		SpriteCircle,
		PanelNum
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem))
		};
	}

	public void RefreshPowerVisible(bool isVisible)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(isVisible);
		}
	}
}
