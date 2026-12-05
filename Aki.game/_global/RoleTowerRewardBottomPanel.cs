using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerRewardBottomPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int TxtNum = 0;

		public const int PnlHLayout = 1;

		public const int PnlGift = 2;

		public const int SprBarFill = 3;
	}

	private GenericLayout<RoleTowerScoreGiftItem, RoleTowerScoreGiftData>? GiftLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<RoleTowerScoreGiftItem> gridProxyCreateFunction = () => new RoleTowerScoreGiftItem();
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		GiftLayout = new GenericLayout<RoleTowerScoreGiftItem, RoleTowerScoreGiftData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void Refresh()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		int curScore = RoleTowerModel.Instance.GetCurScore();
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(curScore.ToString(), true);
		}
		List<RoleTowerScoreReward> sortedScoreRewardCfgList = RoleTowerModel.Instance.GetSortedScoreRewardCfgList();
		List<RoleTowerScoreGiftData> list = new List<RoleTowerScoreGiftData>();
		foreach (RoleTowerScoreReward item in sortedScoreRewardCfgList)
		{
			RoleTowerScoreReward current = item;
			list.Add(new RoleTowerScoreGiftData
			{
				ScoreRewardId = current.Id
			});
		}
		GiftLayout?.RefreshByData(list);
		RefreshProgressBar(curScore, sortedScoreRewardCfgList);
	}

	private void RefreshProgressBar(int curScore, IReadOnlyList<RoleTowerScoreReward> scoreRewards)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(3);
		if (sprite == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (RoleTowerScoreReward scoreReward in scoreRewards)
		{
			RoleTowerScoreReward current = scoreReward;
			list.Add(current.NeedScore);
		}
		int count = list.Count;
		if (count == 0)
		{
			sprite.SetFillAmount(0f);
			return;
		}
		int i;
		for (i = 0; i < count && curScore >= list[i]; i++)
		{
		}
		float fillAmount;
		if (i >= count)
		{
			fillAmount = 1f;
		}
		else
		{
			int num = ((i != 0) ? list[i - 1] : 0);
			int num2 = list[i];
			float num3 = ((num2 > num) ? ((float)(curScore - num) / (float)(num2 - num)) : 0f);
			fillAmount = ((float)i + num3) / (float)count;
		}
		sprite.SetFillAmount(fillAmount);
	}
}
