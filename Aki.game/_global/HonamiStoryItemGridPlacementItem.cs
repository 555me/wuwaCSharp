using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryItemGridPlacementItem : UiPanelBase
{
	private enum EPlacement
	{
		TipsPlacement,
		DragPlacementSprite
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite))
		};
	}

	public void Refresh()
	{
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		if (backpackLogicState == EHonamiStoryBackpackLogicState.TipsWithPlugins || backpackLogicState == EHonamiStoryBackpackLogicState.DraggingPlugins)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(backpackLogicState == EHonamiStoryBackpackLogicState.TipsWithPlugins);
			}
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(backpackLogicState == EHonamiStoryBackpackLogicState.DraggingPlugins);
			}
		}
	}
}
