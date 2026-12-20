using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MingSu.View;

public class MingSuView : CollectItemViewBase
{
	private static class EChildType
	{
		public const int LeftButton = 0;

		public const int RightButton = 1;

		public const int ExpBarSprite = 2;

		public const int LevelText = 3;

		public const int ExpText = 4;

		public const int RewardItemScrollbar = 5;

		public const int ContentItem = 6;

		public const int TipsText = 7;

		public const int ConfirmButton = 8;

		public const int ConfirmText = 9;

		public const int ConfirmButtonItem = 10;

		public const int CountText = 11;

		public const int ItemButton = 12;

		public const int CloseButton = 13;
	}

	private GenericLayout<CollectSmallItemGrid, IRewardItemData>? RewardItemScrollView;

	private MingSuDefine.EMingSuShowState ShowState;

	private int? LoadSequenceHandleId;

	private UUISprite? ExpBarSprite;

	private bool IsInLevelUpDisplay;

	public MingSuView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		Log.Instance.Info((ELogModule)60, (ELogAuthor)59, "创建鸣素体界面!!!!", default(ReadOnlySpan<(string, object)>));
		InitComponent();
	}

	protected override void OnBegined()
	{
		ChildPopView?.PopItem.OverrideBackBtnCallBack(() =>
		{
		});
		InitView();
	}

	protected override void OnAfterShow()
	{
		UiViewSequence.PlaySequencePurely("Show");
	}

	protected override void OnEnded()
	{
		if (LoadSequenceHandleId.HasValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadSequenceHandleId.Value);
			LoadSequenceHandleId = null;
		}
		ExpBarSprite = null;
	}

	private void InitComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIScrollViewWithScrollbarComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnLeftMove)),
			(1, new Action(OnRightMove)),
			(8, new Action(OnAddCore)),
			(12, new Action(OnClickedItemButton)),
			(13, new Action(OnClickedCloseButton))
		};
	}

	private void InitView()
	{
		ExpBarSprite = GetSprite(2);
		RefreshAll();
	}

	private void RefreshShowLevel(int level)
	{
		UUIText text = GetText(3);
		int targetDragonPoolMaxLevelById = MingSuModel.Instance.GetTargetDragonPoolMaxLevelById(PoolConfigId);
		int num = level;
		if (num > targetDragonPoolMaxLevelById)
		{
			num = targetDragonPoolMaxLevelById;
		}
		LguiUtil.Instance.SetLocalTextNew(text, "MingSuLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		CurrentShowLevel = num;
		MingSuModel.Instance.CurrentPreviewLevel = CurrentShowLevel;
	}

	private void RefreshLeftRightBtnState()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(0)).RootUIComp.Get();
		UUIItem val2 = ((ULGUIBehaviour)GetButton(1)).RootUIComp.Get();
		if (CurrentShowLevel == 1)
		{
			val.SetUIActive(false);
			val2.SetUIActive(true);
		}
		else if (CurrentShowLevel == MingSuModel.Instance.GetTargetDragonPoolMaxLevelById(PoolConfigId))
		{
			val2.SetUIActive(false);
			val.SetUIActive(true);
		}
		else
		{
			val2.SetUIActive(true);
			val.SetUIActive(true);
		}
	}

	private void RefreshCoreData()
	{
		MingSuModel instance = MingSuModel.Instance;
		int targetDragonPoolLevelById = instance.GetTargetDragonPoolLevelById(PoolConfigId);
		int targetDragonPoolMaxLevelById = instance.GetTargetDragonPoolMaxLevelById(PoolConfigId);
		UUIText text = GetText(4);
		if (CurrentShowLevel == targetDragonPoolLevelById + 1 || (CurrentShowLevel == targetDragonPoolLevelById && CurrentShowLevel == targetDragonPoolMaxLevelById))
		{
			int num = targetDragonPoolLevelById;
			ShowState = MingSuDefine.EMingSuShowState.OnGoing;
			if (instance.GetTargetDragonPoolActiveById(PoolConfigId) == 2)
			{
				ShowState = MingSuDefine.EMingSuShowState.Done;
			}
			if (targetDragonPoolLevelById == targetDragonPoolMaxLevelById)
			{
				num--;
			}
			int targetDragonPoolLevelNeedCoreById = instance.GetTargetDragonPoolLevelNeedCoreById(PoolConfigId, num);
			int num2 = ((instance.GetTargetDragonPoolActiveById(PoolConfigId) == 2) ? targetDragonPoolLevelNeedCoreById : instance.GetTargetDragonPoolCoreCountById(PoolConfigId));
			float fillAmount = (float)num2 / (float)targetDragonPoolLevelNeedCoreById;
			ExpBarSprite.SetFillAmount(fillAmount);
			text.SetText(num2 + "/" + targetDragonPoolLevelNeedCoreById, true);
		}
		else if (CurrentShowLevel <= targetDragonPoolLevelById)
		{
			ShowState = MingSuDefine.EMingSuShowState.Done;
			int targetDragonPoolLevelNeedCoreById2 = instance.GetTargetDragonPoolLevelNeedCoreById(PoolConfigId, CurrentShowLevel - 1);
			text.SetText(targetDragonPoolLevelNeedCoreById2 + "/" + targetDragonPoolLevelNeedCoreById2, true);
			ExpBarSprite.SetFillAmount(1f);
		}
		else if (CurrentShowLevel > targetDragonPoolLevelById + 1)
		{
			ShowState = MingSuDefine.EMingSuShowState.NoStart;
			text.SetText("0/" + instance.GetTargetDragonPoolLevelNeedCoreById(PoolConfigId, CurrentShowLevel - 1), true);
			ExpBarSprite.SetFillAmount(0f);
		}
	}

	private void RefreshReward()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		List<IRewardItemData> targetDragonPoolLevelRewardById = MingSuModel.Instance.GetTargetDragonPoolLevelRewardById(PoolConfigId, CurrentShowLevel - 1);
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		if (RewardItemScrollView == null)
		{
			RewardItemScrollView = new GenericLayout<CollectSmallItemGrid, IRewardItemData>((UUILayoutBase)((AActor)((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass())), OnCreateRewardItem);
		}
		RewardItemScrollView.RefreshByData(targetDragonPoolLevelRewardById);
	}

	private CollectSmallItemGrid OnCreateRewardItem()
	{
		CollectSmallItemGrid collectSmallItemGrid = new CollectSmallItemGrid();
		collectSmallItemGrid.BindOnExtendToggleRelease(OnExtendToggleRelease);
		collectSmallItemGrid.BindOnCanExecuteChange((object? _, bool __, EToggleState ___) => false);
		return collectSmallItemGrid;
	}

	private void OnExtendToggleRelease(MediumItemGridExtendCallback callbackParameter)
	{
		if (callbackParameter.MediumItemGrid.IsHover)
		{
			IRewardItemData rewardItemData = callbackParameter.Data as IRewardItemData;
			if (rewardItemData?.ItemInfo != null)
			{
				ItemController.Instance.OpenItemTipsByItemId(rewardItemData.ItemInfo.Id);
			}
		}
	}

	private void RefreshCostItem()
	{
		UUIText text = GetText(7);
		if (MingSuModel.Instance.GetTargetDragonPoolActiveById(PoolConfigId) == 2)
		{
			ShowState = MingSuDefine.EMingSuShowState.Finish;
		}
		if (ShowState == MingSuDefine.EMingSuShowState.OnGoing)
		{
			((UUIItem)text).SetUIActive(false);
		}
		else if (ShowState == MingSuDefine.EMingSuShowState.Done)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "MingSuDoneTips");
			((UUIItem)text).SetUIActive(true);
		}
		else if (ShowState == MingSuDefine.EMingSuShowState.NoStart)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "MingSuNotDoneTips");
			((UUIItem)text).SetUIActive(true);
		}
		else if (ShowState == MingSuDefine.EMingSuShowState.Finish)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "MingSuDoneTips");
			((UUIItem)text).SetUIActive(true);
		}
	}

	private void RefreshAddButton()
	{
		UUIText text = GetText(9);
		bool flag = MingSuModel.Instance.GetTargetDragonPoolActiveById(PoolConfigId) == 2;
		GetItem(10).SetUIActive(!flag);
		if (!flag)
		{
			int targetDragonPoolLevelById = MingSuModel.Instance.GetTargetDragonPoolLevelById(PoolConfigId);
			if (CurrentShowLevel == targetDragonPoolLevelById + 1)
			{
				LguiUtil.Instance.SetLocalText(text, "MingSuTi_Text3");
			}
			else
			{
				LguiUtil.Instance.SetLocalText(text, "MingSuTi_Text4");
			}
		}
	}

	private void RefreshCountText()
	{
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(40040001);
		GetText(11).SetText(itemCountByConfigId.ToString(), true);
	}

	private void JumpLevel()
	{
		int targetDragonPoolMaxLevelById = MingSuModel.Instance.GetTargetDragonPoolMaxLevelById(PoolConfigId);
		int targetDragonPoolLevelById = MingSuModel.Instance.GetTargetDragonPoolLevelById(PoolConfigId);
		if (targetDragonPoolLevelById == targetDragonPoolMaxLevelById)
		{
			CurrentShowLevel = targetDragonPoolLevelById;
		}
		else
		{
			CurrentShowLevel = targetDragonPoolLevelById + 1;
		}
		RefreshAll();
	}

	private void RefreshAll()
	{
		RefreshShowLevel(CurrentShowLevel);
		RefreshLeftRightBtnState();
		RefreshCoreData();
		RefreshReward();
		RefreshCostItem();
		RefreshAddButton();
		RefreshCountText();
	}

	protected override void OnUpdateDragonPoolView()
	{
		JumpLevel();
	}

	protected override void OnSubmitItemLevelUp()
	{
		SetActive(visibility: false);
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: true);
	}

	protected override void OnSubmitItemLevelMax()
	{
		SetActive(visibility: false);
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: true);
	}

	protected override void OnSubmitItemLevelUpSequencePlayFail()
	{
		IsInLevelUpDisplay = false;
		SetActive(visibility: true);
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: false);
	}

	protected override void OnCollectItemCountChanged(int count)
	{
		RefreshCountText();
	}

	protected override void OnLevelMaxSequenceFinished()
	{
		SetActive(visibility: true);
		IsInLevelUpDisplay = false;
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: false);
	}

	protected override void OnLevelUpSequenceFinished()
	{
		SetActive(visibility: true);
		IsInLevelUpDisplay = false;
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: false);
	}

	private void OnLeftMove()
	{
		CurrentShowLevel--;
		RefreshAll();
		Log.Instance.Info((ELogModule)60, (ELogAuthor)59, "当前等级: " + CurrentShowLevel + " left " + MingSuModel.Instance.GetTargetDragonPoolMaxLevelById(PoolConfigId), default(ReadOnlySpan<(string, object)>));
	}

	private void OnRightMove()
	{
		CurrentShowLevel++;
		RefreshAll();
		Log.Instance.Info((ELogModule)60, (ELogAuthor)59, "当前等级: " + CurrentShowLevel + " right " + MingSuModel.Instance.GetTargetDragonPoolMaxLevelById(PoolConfigId), default(ReadOnlySpan<(string, object)>));
	}

	private void OnAddCore()
	{
		if (IsInLevelUpDisplay)
		{
			return;
		}
		MingSuModel instance = MingSuModel.Instance;
		int targetDragonPoolLevelById = instance.GetTargetDragonPoolLevelById(PoolConfigId);
		if (CurrentShowLevel == targetDragonPoolLevelById + 1)
		{
			if (instance.CheckUp(PoolConfigId))
			{
				instance.MingSuLastLevel = instance.GetTargetDragonPoolLevelById(PoolConfigId);
				if (instance.CanLevelUp(PoolConfigId))
				{
					IsInLevelUpDisplay = true;
				}
				MingSuController.SendHandInMingSuRequest(PoolConfigId);
				Log.Instance.Info((ELogModule)60, (ELogAuthor)59, "可以升级", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnSubmitItemFail);
				Log.Instance.Info((ELogModule)60, (ELogAuthor)59, "不可升级!!!!", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			JumpLevel();
		}
	}

	private void OnClickedItemButton()
	{
		ItemController.Instance.OpenItemTipsByItemId(40040001);
	}

	private void OnClickedCloseButton()
	{
		CloseMe();
	}
}
