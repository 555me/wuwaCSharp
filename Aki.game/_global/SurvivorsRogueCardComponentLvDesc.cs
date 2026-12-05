using System;
using System.Collections.Generic;
using UnrealEngine;

public class SurvivorsRogueCardComponentLvDesc : SurvivorsRogueCardComponent
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override string? OnGetResourceId()
	{
		return "UiItem_SurvivorsCardTips";
	}

	public override ECardMountPos GetLayoutLevel()
	{
		return ECardMountPos.Bottom;
	}

	protected override void OnRefresh(params object?[] params_)
	{
		int? num = ((params_.Length != 0 && params_[0] != null) ? ((int?)params_[0]) : ((int?)null));
		ESurvivorsRogueItemType eSurvivorsRogueItemType = ((params_.Length > 1 && params_[1] != null) ? ((ESurvivorsRogueItemType)(int)params_[1]) : ESurvivorsRogueItemType.Normal);
		if (!num.HasValue || num.Value == 0)
		{
			SetActive(visibility: false);
			return;
		}
		switch (eSurvivorsRogueItemType)
		{
		case ESurvivorsRogueItemType.Character:
			SetText("SurvivorsCard_RoleLv", num.Value.ToString());
			break;
		case ESurvivorsRogueItemType.Weapon:
			SetText("SurvivorsCard_WeaponLv", num.Value.ToString());
			break;
		}
		SetActive(visibility: true);
	}

	public void SetText(string txtId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), txtId, args);
	}
}
