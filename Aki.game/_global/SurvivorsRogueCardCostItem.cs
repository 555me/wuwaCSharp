using System;
using System.Collections.Generic;
using UnrealEngine;

public class SurvivorsRogueCardCostItem : SurvivorsRogueCardComponent
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	protected override string? OnGetResourceId()
	{
		return "UiItem_SurvivorsCardCost";
	}

	public override ECardMountPos GetLayoutLevel()
	{
		return ECardMountPos.Bottom;
	}

	protected override void OnRefresh(params object?[] params_)
	{
		int? num = ((params_.Length != 0 && params_[0] != null) ? ((int?)params_[0]) : ((int?)null));
		bool flag = params_.Length > 1 && params_[1] != null && (bool)params_[1];
		if (!num.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		int currencyCount = SurvivorsRogueModel.Instance.BattleData.GetCurrencyCount();
		SetCost(num.Value, flag && currencyCount < num.Value);
		SetActive(visibility: true);
	}

	public void SetCostItem(int costItemId)
	{
		SetItemIcon(GetTexture(0), costItemId);
	}

	public void SetCost(int cost, bool useChangeColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		text.SetText(cost.ToString(), true);
		bool flag = useChangeColor;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}
}
