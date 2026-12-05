using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RacingBetsCostItem : UiPanelBase
{
	private enum EComponent
	{
		TipsItem,
		CostText,
		CostIcon
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture))
		};
	}

	public void RefreshUi(int itemId, int count)
	{
		ItemConfig itemConfig = InventoryConfig.Instance?.GetItemConfigData(itemId);
		if (itemConfig != null)
		{
			SetTextureShowUntilLoaded(itemConfig.Icon, GetTexture(2));
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(count.ToString(), true);
			}
		}
	}
}
