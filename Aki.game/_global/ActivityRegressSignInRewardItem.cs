using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressSignInRewardItem : UiPanelBase
{
	private class EComponents
	{
		public const int RootBtn = 0;

		public const int PnlReceive = 1;

		public const int PnlDone = 2;

		public const int TxtNor = 3;

		public const int ItemGrid = 4;

		public const int TxtNum = 5;

		public const int SprLight = 6;
	}

	private SmallItemGrid? ItemGrid;

	private int Index;

	private int Day;

	private Action<int>? OnRewardItemClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickRewardItem)) };
	}

	public void RegisterItemClickCallBack(Action<int> onRewardItemClick)
	{
		OnRewardItemClick = onRewardItemClick;
	}

	protected override void OnStart()
	{
		ItemGrid = new SmallItemGrid();
		ItemGrid.Initialize(((UActorComponent)GetItem(4)).GetOwner());
		ItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		ItemGrid.BindOnExtendToggleClicked(OnRewardItemClicked);
	}

	public void RefreshByData(int index)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		Index = index;
		int num = (Day = index + 1);
		GetText(5).SetText($"0{num}", true);
		bool uIActive = ActivityRegressModel.Instance.CheckSignRewardState(Day, ERegressRewardState.Reached);
		bool uIActive2 = ActivityRegressModel.Instance.CheckSignRewardState(Day, ERegressRewardState.Claim);
		ERegressRewardState signRewardState = ActivityRegressModel.Instance.GetSignRewardState(num);
		string signRewardLocalTextKeyByState = ActivityRegressModel.Instance.GetSignRewardLocalTextKeyByState(signRewardState);
		UUIText text = GetText(3);
		LguiUtil.Instance.SetLocalTextNew(text, signRewardLocalTextKeyByState);
		GetItem(1).SetUIActive(uIActive);
		GetItem(2).SetUIActive(uIActive2);
		Nullable signRewardConfigByIndex = ActivityRegressModel.Instance.GetSignRewardConfigByIndex(index);
		IRegressRewardItemInfo signRewardPreviewItemInfo = ActivityRegressModel.Instance.GetSignRewardPreviewItemInfo(signRewardConfigByIndex.Value);
		ActivityRegressHelper.RefreshItemGridByData(ItemGrid, signRewardPreviewItemInfo);
	}

	private void OnRewardItemClicked(MediumItemGridExtendCallback _)
	{
		OnClickRewardItem();
	}

	private void OnClickRewardItem()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityRegressModel.Instance.CheckSignRewardState(Day, ERegressRewardState.Reached))
		{
			OnRewardItemClick?.Invoke(Index);
			return;
		}
		Nullable signRewardConfigByIndex = ActivityRegressModel.Instance.GetSignRewardConfigByIndex(Index);
		int? item = ActivityRegressModel.Instance.GetSignRewardPreviewReward(signRewardConfigByIndex.Value).Item1;
		if (item.HasValue)
		{
			ItemController.Instance.OpenItemTipsByItemId(item.Value);
		}
	}
}
