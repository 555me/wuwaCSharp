using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleSettleDataInfoPanel : UiPanelBase
{
	private const int BOSS_EVENT_TYPE = 5;

	private const int DIFFICULT_EVENT_TYPE = 4;

	private const int SIMPLE_EVENT_TYPE = 3;

	private const int RANDOM_EVENT_TYPE = 1;

	public int IncId;

	public InstResultView? ResultView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText))
		};
	}

	protected override void OnBeforeShow()
	{
		GetText(0).SetText(ResultView.Score.ToString(), true);
		GetText(1).SetText(ResultView.EventCount.ToString(), true);
		GetText(2).SetText(ResultView.SumMoodConsume.ToString(), true);
		GetText(3).SetText(ResultView.SumGoldAdd.ToString(), true);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (EventInfo eventInfo in ResultView.EventInfos)
		{
			if (eventInfo.EventType == 5)
			{
				num = eventInfo.Count;
			}
			if (eventInfo.EventType == 4)
			{
				num2 = eventInfo.Count;
			}
			if (eventInfo.EventType == 3)
			{
				num3 = eventInfo.Count;
			}
			if (eventInfo.EventType == 1)
			{
				num4 = eventInfo.Count;
			}
		}
		GetText(4).SetText(num.ToString(), true);
		GetText(5).SetText(num2.ToString(), true);
		GetText(6).SetText(num3.ToString(), true);
		GetText(7).SetText(num4.ToString(), true);
		GetText(8).SetText(ResultView.ShopItemCount.ToString(), true);
		if (ResultView.ShopItemCount == 0 && ResultView.ShopItemMax)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "RogueRes_Settle_ItemMaxCount");
		}
		else
		{
			GetText(8).SetText(ResultView.ShopItemCount.ToString(), true);
		}
		if (ResultView.SkillPoint == 0 && ResultView.SkillPointMax)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "RogueRes_Settle_ItemMaxCount");
		}
		else
		{
			GetText(9).SetText(ResultView.SkillPoint.ToString(), true);
		}
		if (ResultView.NewIllustrationCount == 0 && ResultView.IllustrationMax)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "RogueRes_Settle_ItemMaxCount");
		}
		else
		{
			GetText(10).SetText(ResultView.NewIllustrationCount.ToString(), true);
		}
	}
}
