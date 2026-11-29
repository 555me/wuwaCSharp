using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrTaskBottomPanel : UiPanelBase
{
	private GenericLayout<RewardItem, int>? RewardLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		CreateRewardLayout();
		Refresh();
	}

	public void Refresh()
	{
		RefreshReward();
	}

	private void CreateRewardLayout()
	{
		RewardLayout = new GenericLayout<RewardItem, int>((UUILayoutBase)(object)GetHorizontalLayout(1), () => new RewardItem());
	}

	public void RefreshReward()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		List<InfrV2ScoreReward> list = new List<InfrV2ScoreReward>(VillageInfrConfig.Instance.GetScoreReward());
		list.Sort((InfrV2ScoreReward a, InfrV2ScoreReward b) => a.Score - b.Score);
		List<int> list2 = new List<int>();
		foreach (InfrV2ScoreReward item in list)
		{
			InfrV2ScoreReward current = item;
			list2.Add(current.Id);
		}
		RewardLayout.RefreshByData(list2);
		InfrV2ScoreReward val = list[0];
		foreach (InfrV2ScoreReward item2 in list)
		{
			InfrV2ScoreReward current2 = item2;
			if (current2.Score > val.Score)
			{
				val = current2;
			}
		}
		int score = val.Score;
		int rewardScore = VillageInfrModel.Instance.GetRewardScore();
		GetText(0).SetText(rewardScore.ToString(), true);
		GetSprite(4).SetFillAmount((float)Math.Min((double)rewardScore / (double)score, 1.0));
	}
}
