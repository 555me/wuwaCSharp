using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GachaAccumulateTipsItemContentStage : GachaAccumulateTipsContentBase
{
	private enum EComponent
	{
		ButtonClick,
		TextDescription,
		TextureIcon,
		PanelCheck,
		PanelCount,
		TextCount,
		PanelTips,
		TextTips
	}

	private UiSequencePlayer? UiSequencePlayer;

	private int AccumulateId;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickEntry));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UiSequencePlayer = new UiSequencePlayer(RootItem);
	}

	private void OnClickEntry()
	{
		UiManager.Instance.OpenView(EUiViewName.GachaAccumulateBonusView, AccumulateId);
	}

	public override void RefreshView(int accumulateId, bool needAnimate = true)
	{
		AccumulateId = accumulateId;
		GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(accumulateId);
		if (accumulateData != null)
		{
			bool ifAllRewardAchieved = accumulateData.GetIfAllRewardAchieved();
			bool ifTakeAllRewardIncludingCyclic = accumulateData.GetIfTakeAllRewardIncludingCyclic();
			GetItem(3).SetUIActive(ifTakeAllRewardIncludingCyclic);
			RefreshNextRewardIconAndCount(accumulateData, ifAllRewardAchieved, ifTakeAllRewardIncludingCyclic);
			RefreshDescText(accumulateData, ifAllRewardAchieved);
			RefreshUnTakeTips(accumulateData);
			if (needAnimate)
			{
				UiSequencePlayer?.PlaySequencePurely("Start");
			}
		}
	}

	private void RefreshNextRewardIconAndCount(GachaAccumulateData accumulateData, bool allDone, bool allClaimed)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		RewardItemData tipsShowReward = accumulateData.GetTipsShowReward();
		if (tipsShowReward == null)
		{
			GetItem(4).SetUIActive(false);
			return;
		}
		UUITexture texture = GetTexture(2);
		SetTextureByPath(tipsShowReward.GetConfig().Icon, texture);
		bool flag = allClaimed;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
		GetItem(4).SetUIActive(!allDone);
		if (!allDone)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "GachaAccumulateTipsText", new _003C_003Ez__ReadOnlySingleElementList<object>(tipsShowReward.Count.ToString()));
		}
	}

	private void RefreshDescText(GachaAccumulateData accumulateData, bool allDone)
	{
		((UUIItem)GetText(1)).SetUIActive(true);
		int nextRewardNeedGachaNum = accumulateData.GetNextRewardNeedGachaNum();
		string textStringId = ((nextRewardNeedGachaNum > 0) ? "GachaAccumulateTipsProgressTipsText" : "GachaAccumulateTipsProgressFinishText");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(nextRewardNeedGachaNum.ToString()));
	}

	private void RefreshUnTakeTips(GachaAccumulateData accumulateData)
	{
		int unTakeRewardNum = accumulateData.GetUnTakeRewardNum();
		GetItem(6).SetUIActive(unTakeRewardNum > 0);
		if (unTakeRewardNum > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "GachaAccumulateTipsUnTakeNumText", new _003C_003Ez__ReadOnlySingleElementList<object>(unTakeRewardNum.ToString()));
		}
	}
}
