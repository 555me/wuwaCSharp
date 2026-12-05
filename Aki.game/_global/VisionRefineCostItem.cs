using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionRefineCostItem : UiPanelBase
{
	private enum EComponent
	{
		TxtTips,
		TxtCost,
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

	public void SetCost(int itemId, int costCount)
	{
		SetItemIcon(GetTexture(2), itemId);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(costCount.ToString(), true);
		}
	}
}
