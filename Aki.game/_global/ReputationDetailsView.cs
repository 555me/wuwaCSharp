using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ReputationDetailsView : UiViewBase
{
	private enum EReputationDetailsView
	{
		CloseButton,
		TipsButton,
		ReceiveButton,
		ReceiveInteractionGroup,
		RewardButton,
		InfluenceTexture,
		ReputationProgress,
		InfluenceText,
		AreaText,
		ProgressValue,
		RewardItem
	}

	private IReputationDetailsData? Data;

	private InfluenceRewardItem? RewardItem;

	private Nullable Config;

	public ReputationDetailsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIInteractionGroup));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(CloseClick));
		num++;
		span2[num] = (1, new Action(TipsClick));
		num++;
		span2[num] = (2, new Action(ReceiveClick));
		num++;
		span2[num] = (4, new Action(RewardClick));
		BtnBindInfo = list2;
	}

	private void CloseClick()
	{
		CloseMe();
	}

	private void TipsClick()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue)
		{
			Influence value = Config.Value;
			IntPair[] param = value.ReputationItem();
			UiManager.Instance.OpenView(EUiViewName.ReputationTips, param);
		}
	}

	private void ReceiveClick()
	{
		InfluenceReputationController.Instance.RequestInfluenceReward(Data.InfluenceId);
	}

	private void RewardClick()
	{
		UiManager.Instance.OpenView(EUiViewName.ReputationRewardsView, Data.InfluenceId);
	}

	protected override void OnBeforeCreate()
	{
		Data = (IReputationDetailsData)OpenParam;
	}

	protected override void OnStart()
	{
		RewardItem = new InfluenceRewardItem(GetItem(10));
	}

	protected override void OnAfterShow()
	{
		Config = InfluenceConfig.Instance.GetInfluenceConfig(Data.InfluenceId);
		InitView();
		RefreshView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ReceiveReputationReward, (Action)RefreshEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ReceiveReputationReward, (Action)RefreshEvent);
	}

	private void RefreshEvent()
	{
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		RewardItem.Destroy();
		RewardItem = null;
	}

	protected void RefreshView()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		(bool, IntPair)? canReceiveReward = InfluenceReputationModel.Instance.GetCanReceiveReward(Data.InfluenceId);
		if (canReceiveReward.HasValue)
		{
			(bool, IntPair) value = canReceiveReward.Value;
			(int, int) reputationProgress = InfluenceReputationModel.Instance.GetReputationProgress(Data.InfluenceId);
			RefreshProgress(reputationProgress.Item1, reputationProgress.Item2);
			RefreshRewardItem(value.Item2, value.Item1);
			((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(!value.Item1);
			if (!value.Item1)
			{
				GetInteractionGroup(3).SetInteractable(reputationProgress.Item1 >= value.Item2.Item1);
			}
		}
	}

	protected void RefreshProgress(int current, int max)
	{
		LguiUtil.Instance.SetLocalText(GetText(9), "ReputationNormalValue", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { current, max }));
		GetSprite(6).SetFillAmount((float)current / (float)max);
	}

	protected void InitView()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(7);
			Influence value = Config.Value;
			instance.SetLocalTextNew(text, value.Title);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(8);
			value = Config.Value;
			instance2.SetLocalTextNew(text2, value.ExtraDesc);
			value = Config.Value;
			SetTextureByPath(value.Logo, GetTexture(5));
		}
	}

	private void RefreshRewardItem(IntPair reward, bool isReceived)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RewardItem.UpdateItem(reward, isReceived);
		if (isReceived)
		{
			RewardItem.SetAllReceivedTitle();
		}
	}
}
