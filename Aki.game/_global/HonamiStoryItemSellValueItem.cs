using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryItemSellValueItem : UiPanelBase
{
	private enum EValue
	{
		Icon,
		Txt
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		int activityId = HonamiStoryModel.Instance.ActivityId;
		HonamiStoryActivity value = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(activityId).Value;
		int outCoinItemId = value.OutCoinItemId;
		SetItemIcon(GetTexture(0), outCoinItemId);
	}

	public void Refresh(HonamiStoryItemDataBase itemData)
	{
		int sellPrice = itemData.GetSellPrice();
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(HonamiStoryUtil.GetPriceNumFormat(sellPrice), true);
		}
	}
}
