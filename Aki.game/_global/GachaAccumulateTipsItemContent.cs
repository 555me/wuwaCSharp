using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GachaAccumulateTipsItemContent : GachaAccumulateTipsContentBase
{
	private enum EComponent
	{
		ButtonGo,
		Texture,
		NumText,
		ProgressText,
		TipsText,
		NumItem,
		AllFinishItem,
		RewardUnTakeTipsItem,
		RewardUnTakeNumText
	}

	private UiSequencePlayer? UiSequencePlayer;

	private int AccumulateId;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnButtonGoClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UiSequencePlayer = new UiSequencePlayer(RootItem);
	}

	private void OnButtonGoClick()
	{
		UiManager.Instance.OpenView(EUiViewName.GachaAccumulateBonusView, AccumulateId);
	}

	public override void RefreshView(int accumulateId, bool needAnimate = true)
	{
		AccumulateId = accumulateId;
		GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(accumulateId);
		if (accumulateData != null)
		{
			RefreshRewardTexture(accumulateData);
			RefreshRewardNum(accumulateData);
			RefreshAllFinishItem(accumulateData);
			RefreshRewardUnTakeItem(accumulateData);
			RefreshProgressText(accumulateData);
			RefreshProgressTipsText(accumulateData);
			RefreshNumItem(accumulateData);
			if (needAnimate)
			{
				PlayStartSequence();
			}
		}
	}

	private void PlayStartSequence()
	{
		UiSequencePlayer?.PlaySequencePurely("Start");
	}

	private void RefreshRewardTexture(GachaAccumulateData accumulateData)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		RewardItemData tipsShowReward = accumulateData.GetTipsShowReward();
		if (tipsShowReward != null)
		{
			UUITexture texture = GetTexture(1);
			SetTextureByPath(tipsShowReward.GetConfig().Icon, texture);
			bool ifTakeAllRewardIncludingCyclic = accumulateData.GetIfTakeAllRewardIncludingCyclic();
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(ifTakeAllRewardIncludingCyclic, ref val);
		}
	}

	private void RefreshRewardNum(GachaAccumulateData accumulateData)
	{
		RewardItemData tipsShowReward = accumulateData.GetTipsShowReward();
		if (tipsShowReward != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "GachaAccumulateTipsText", new _003C_003Ez__ReadOnlySingleElementList<object>(tipsShowReward.Count.ToString()));
		}
	}

	private void RefreshAllFinishItem(GachaAccumulateData accumulateData)
	{
		GetItem(6).SetUIActive(accumulateData.GetIfTakeAllRewardIncludingCyclic());
	}

	private void RefreshNumItem(GachaAccumulateData accumulateData)
	{
		GetItem(5).SetUIActive(!accumulateData.GetIfAllRewardAchieved());
	}

	private void RefreshRewardUnTakeItem(GachaAccumulateData accumulateData)
	{
		int unTakeRewardNum = accumulateData.GetUnTakeRewardNum();
		GetItem(7).SetUIActive(unTakeRewardNum > 0);
		if (unTakeRewardNum > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "GachaAccumulateTipsUnTakeNumText", new _003C_003Ez__ReadOnlySingleElementList<object>(unTakeRewardNum.ToString()));
		}
	}

	private void RefreshProgressText(GachaAccumulateData accumulateData)
	{
		(int, int) progress = accumulateData.GetProgress();
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "GachaAccumulateTipsProgressText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			progress.Item1.ToString(),
			progress.Item2.ToString()
		}));
	}

	private void RefreshProgressTipsText(GachaAccumulateData accumulateData)
	{
		int nextRewardNeedGachaNum = accumulateData.GetNextRewardNeedGachaNum();
		UUIText text = GetText(4);
		if (nextRewardNeedGachaNum > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "GachaAccumulateTipsProgressTipsText", new _003C_003Ez__ReadOnlySingleElementList<object>(nextRewardNeedGachaNum.ToString()));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "GachaAccumulateTipsProgressFinishText", new _003C_003Ez__ReadOnlySingleElementList<object>(nextRewardNeedGachaNum.ToString()));
		}
	}
}
