using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoLimitedTimeRewardBottomItem : UiPanelBase
{
	private enum EComponents
	{
		ProgressNum,
		RewardLayout,
		GiftItem,
		ProgressBar
	}

	private const int REWARD_ITEM_WIDTH = 130;

	private GenericLayout<GiftItem, int>? GiftLayout;

	private float ProgressBarWidth;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GiftLayout = new GenericLayout<GiftItem, int>(GetLayoutBase(1), CreateGiftItem);
		ProgressBarWidth = ((UUIItem)GetSprite(3)).GetWidth();
	}

	private GiftItem CreateGiftItem()
	{
		return new GiftItem
		{
			ReceiveCallback = OnReceiveCallback
		};
	}

	private void OnReceiveCallback()
	{
		Refresh();
	}

	public void Refresh()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		int currentMilestone = KurotatoActivityController.Instance.GetActivityData().GetCurrentMilestone();
		List<int> list = new List<int>();
		foreach (KurotatoScoreAward item in KurotatoConfig.Instance.GetAllKurotatoScoreAwardConfig())
		{
			KurotatoScoreAward current = item;
			list.Add(current.Id);
		}
		RefreshProgressItem(currentMilestone, list);
	}

	public void RefreshProgressItem(int currentProgress, IReadOnlyList<int> tabIdList)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(currentProgress.ToString(), true);
		}
		float num = 0f;
		float num2 = 0f;
		int count = tabIdList.Count;
		int num3 = 0;
		for (int i = 0; i < count; i++)
		{
			int rewardId = tabIdList[i];
			KurotatoScoreAward value = KurotatoConfig.Instance.GetKurotatoScoreAwardConfigById(rewardId).Value;
			if (currentProgress >= value.Score)
			{
				num += 1f / (float)count;
			}
			else if (currentProgress > num3)
			{
				int score = value.Score;
				float num4 = ProgressBarWidth / (float)count - 130f;
				float num5 = (float)(currentProgress - num3) / (float)(score - num3);
				num2 = (num4 * num5 + 65f) / ProgressBarWidth;
				break;
			}
			num3 = value.Score;
		}
		GetSprite(3).SetFillAmount(num + num2);
		GiftLayout?.RefreshByData(tabIdList);
	}
}
