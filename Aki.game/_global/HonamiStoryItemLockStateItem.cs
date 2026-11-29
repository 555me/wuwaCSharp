using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryItemLockStateItem : UiPanelBase
{
	private enum EItemLock
	{
		Mask
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	public void RefreshMask(bool enable, HonamiStoryItemDataBase itemData, EHonamiStoryBackpackType backpackType)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(enable);
		}
		if (enable)
		{
			UUIItem? rootItem = RootItem;
			HonamiStoryModel instance = HonamiStoryModel.Instance;
			EHonamiStoryBackpack backpackId = HonamiStoryDefine.Instance.HonamiBackpackTypeMap[backpackType];
			HonamiStoryBackpackData backPackData = instance.GetBackPackData((int)backpackId);
			int gridWidth = itemData.GetGridWidth();
			int gridHeight = itemData.GetGridHeight();
			int num = backPackData.GetCellWidth() * gridWidth + (gridWidth - 1) * backPackData.GetCellHorizontalInterval();
			int num2 = backPackData.GetCellHeight() * gridHeight + (gridHeight - 1) * backPackData.GetCellVerticalInterval();
			rootItem.SetWidth((float)num);
			rootItem.SetHeight((float)num2);
		}
	}
}
