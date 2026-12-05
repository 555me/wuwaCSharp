using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeeklyRogueSettleInfoPanelItem : GridProxyAbstract<WeeklyRogueSettleInfoItemData>
{
	private enum EWeeklyRogueSettleInfoPanelItemDefine
	{
		SpriteBg,
		TxtTitle,
		TxtContent,
		ScoreUpItem,
		TxtScoreUp
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
	}

	public override void Refresh(WeeklyRogueSettleInfoItemData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Title);
		GetText(2).SetText(data.Content, true);
		if (data.IsScoreUp)
		{
			WeeklyRogueData activityDataNew = WeeklyRogueModel.Instance.ActivityDataNew;
			if (activityDataNew == null || !activityDataNew.GetCycleConfig().HasValue)
			{
				return;
			}
			int scoreRate = activityDataNew.GetScoreRate();
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "WeRougeFormationIntegralMultiplier", new _003C_003Ez__ReadOnlySingleElementList<object>(scoreRate));
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.IsScoreUp);
		}
	}
}
