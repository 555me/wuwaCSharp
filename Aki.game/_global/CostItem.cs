using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CostItem : UiPanelBase
{
	private enum EComponent
	{
		TipsText,
		CostText,
		CostIcon
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture))
		};
	}

	public void Refresh(ICostData costData)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		text.SetText(costData.Cost.ToString(), true);
		SetItemIcon(GetTexture(2), costData.ItemId);
		bool flag = costData.Cost > costData.Count;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}

	public void RefreshCost(IReadOnlyList<ICostData> costData)
	{
		SetUiActive(visibility: false);
		if (costData.Count > 0)
		{
			SetUiActive(visibility: true);
			ICostData costData2 = costData[0];
			Refresh(costData2);
		}
	}
}
