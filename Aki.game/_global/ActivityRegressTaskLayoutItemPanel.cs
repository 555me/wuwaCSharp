using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressTaskLayoutItemPanel : UiPanelBase, IGridProxy<ActivityRegressTaskScoreRewardGridData>
{
	private class EComponents
	{
		public const int SprBar = 0;

		public const int SprNor = 1;

		public const int SprReceived = 2;

		public const int TxtNum = 3;

		public const int PnlHorItem = 4;

		public const int RedDotItem = 5;

		public const int ItemBaseB2A = 6;

		public const int ItemBaseB2B = 7;

		public const int SprDone = 8;

		public const int BtnReward = 9;
	}

	private ActivityRegressTaskScoreRewardGridData? ScoreRewardGridData;

	private SmallItemGrid? ItemGridA;

	private SmallItemGrid? ItemGridB;

	public IScrollViewDelegate<IGridProxy<ActivityRegressTaskScoreRewardGridData>, ActivityRegressTaskScoreRewardGridData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnBtnRewardClick)) };
	}

	protected override void OnStart()
	{
		ItemGridA = new SmallItemGrid();
		ItemGridA.Initialize(((UActorComponent)GetItem(6)).GetOwner());
		ItemGridA.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		ItemGridA.BindOnExtendToggleClicked(OnExtendToggleClickedA);
		ItemGridB = new SmallItemGrid();
		ItemGridB.Initialize(((UActorComponent)GetItem(7)).GetOwner());
		ItemGridB.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		ItemGridB.BindOnExtendToggleClicked(OnExtendToggleClickedB);
	}

	public void Refresh(ActivityRegressTaskScoreRewardGridData data, bool isSelected, int gridIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		ScoreRewardGridData = data;
		GridIndex = gridIndex;
		List<IRegressRewardItemInfo> regressScoreRewardInfoList = ActivityRegressModel.Instance.GetRegressScoreRewardInfoList(data.Config.Value);
		ERegressRewardState rewardState = data.RewardState;
		IRegressRewardItemInfo data2 = regressScoreRewardInfoList[0];
		ActivityRegressHelper.RefreshItemGridByData(ItemGridA, data2);
		bool flag = regressScoreRewardInfoList.Count > 1;
		ItemGridB.SetUiActive(flag);
		if (flag)
		{
			IRegressRewardItemInfo data3 = regressScoreRewardInfoList[1];
			ActivityRegressHelper.RefreshItemGridByData(ItemGridB, data3);
		}
		UUIText text = GetText(3);
		RegressBonusReward value = data.Config.Value;
		int needScore = value.NeedScore;
		text.SetText($"{needScore}", true);
		((UUIItem)text).useChangeColor = rewardState == ERegressRewardState.Claim;
		if (((UUIItem)text).useChangeColor)
		{
			((UUIItem)text).SetColor(((UUIItem)text).changeColor);
		}
		UUISprite? sprite = GetSprite(0);
		(int, int) regressTaskRelativeScore = ActivityRegressModel.Instance.ActivityData.GetRegressTaskRelativeScore(data.Config.Value);
		int item = regressTaskRelativeScore.Item1;
		int item2 = regressTaskRelativeScore.Item2;
		float fillAmount = (float)item / (float)item2;
		sprite.SetFillAmount(fillAmount);
		GetItem(5).SetUIActive(rewardState == ERegressRewardState.Reached);
		GetItem(1).SetUIActive(rewardState != ERegressRewardState.Claim);
		GetItem(2).SetUIActive(rewardState == ERegressRewardState.Reached);
		GetItem(8).SetUIActive(rewardState == ERegressRewardState.Claim);
	}

	public void Clear()
	{
		ScoreRewardGridData = null;
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(ActivityRegressTaskScoreRewardGridData data, int gridIndex)
	{
		return GridIndex;
	}

	private void OnExtendToggleClickedA(MediumItemGridExtendCallback _)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (ScoreRewardGridData.RewardState == ERegressRewardState.Reached)
		{
			ActivityRegressController.Instance.RequestAllTaskScoreRewards();
			return;
		}
		ItemInfo value = ActivityRegressModel.Instance.GetRegressScoreRewardInfoList(ScoreRewardGridData.Config.Value)[0].ItemInfo.Value;
		int id = value.Id;
		ItemController.Instance.OpenItemTipsByItemId(id);
	}

	private void OnExtendToggleClickedB(MediumItemGridExtendCallback _)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (ScoreRewardGridData.RewardState == ERegressRewardState.Reached)
		{
			ActivityRegressController.Instance.RequestAllTaskScoreRewards();
			return;
		}
		ItemInfo value = ActivityRegressModel.Instance.GetRegressScoreRewardInfoList(ScoreRewardGridData.Config.Value)[1].ItemInfo.Value;
		int id = value.Id;
		ItemController.Instance.OpenItemTipsByItemId(id);
	}

	private void OnBtnRewardClick()
	{
		if (ScoreRewardGridData.RewardState == ERegressRewardState.Reached)
		{
			ActivityRegressController.Instance.RequestAllTaskScoreRewards();
		}
	}
}
