using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleDiyFrameTabView : UiTabViewBase, IMotorcycleDiyTabViewRegister
{
	private class EMotorFrameScrollViewComponent
	{
		public const int LoopScrollView = 0;

		public const int SVContent = 1;

		public const int TogMotorDiyFrameItem = 2;

		public const int BtnOverview = 3;

		public const int TxtTitle = 4;

		public const int LockItem = 5;

		public const int TxtSubTitle = 6;

		public const int TitleGetItem = 7;

		public const int BtnJump = 8;

		public const int TipsItem = 9;

		public const int TxtTipsName = 10;

		public const int TxtJump = 11;
	}

	private LoopScrollView<MotorcycleDiyFrameItem, MotorcycleDiyFrameItemData>? FrameScrollView;

	private List<MotorcycleDiyFrameItemData> CachedFrameDataList = new List<MotorcycleDiyFrameItemData>();

	private UUIExtendToggle? CurrentSelectToggle;

	private int JumpId;

	public Func<SkeletalObserverHandle?>? GetModelHandle { get; set; }

	public Action<int>? OnTabCameraClick { get; set; }

	public Action<EOutlookType, int, int>? OnSelectItemClick { get; set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnBtnJumpClick)) };
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		FrameScrollView = new LoopScrollView<MotorcycleDiyFrameItem, MotorcycleDiyFrameItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateFrameItem, isAsync: true);
		((UActorComponent)GetButton(3)).SetActive(false, false);
	}

	protected override void OnBeforeShow()
	{
		RefreshScrollViewByData(isNeedRefresh: true);
		OnTabCameraClick?.Invoke(0);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorDiyInfoUpdate, (Action)OnFrameInfoUpdate);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoUpdate, (Action)OnFrameInfoUpdate);
	}

	private MotorcycleDiyFrameItem CreateFrameItem()
	{
		return new MotorcycleDiyFrameItem
		{
			OnClickToggleBack = OnClickFrame
		};
	}

	public void RefreshItemScrollView()
	{
		if (FrameScrollView != null)
		{
			RefreshScrollViewByData(isNeedRefresh: true);
		}
	}

	private bool IsSkinBindFrameId(int targetFrameId, int defaultFrameId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorSkin allMotorSkin in MotorDiyConfig.Instance.GetAllMotorSkinList())
		{
			MotorSkin current = allMotorSkin;
			if (current.BindFrame == targetFrameId && targetFrameId != defaultFrameId)
			{
				return true;
			}
		}
		return false;
	}

	private List<MotorcycleDiyFrameItemData> GetFrameItemDataList()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyFrameItemData> list = new List<MotorcycleDiyFrameItemData>();
		List<int> canUseFrameIdsInRegion = MotorcycleDiyModel.Instance.GetCanUseFrameIdsInRegion();
		int defaultFrameId = MotorcycleDiyModel.Instance.GetDefaultFrameId();
		foreach (int item in canUseFrameIdsInRegion)
		{
			Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(item);
			if (motorFrameConfig.HasValue && MotorcycleDiyModel.Instance.GetFrameState(item) != EOutLookState.IsHide && !IsSkinBindFrameId(item, defaultFrameId))
			{
				MotorcycleDiyFrameItemData motorcycleDiyFrameItemData = new MotorcycleDiyFrameItemData();
				motorcycleDiyFrameItemData.ItemId = item;
				MotorFrame value = motorFrameConfig.Value;
				motorcycleDiyFrameItemData.QualityId = value.QualityId;
				value = motorFrameConfig.Value;
				motorcycleDiyFrameItemData.SortIndex = value.SortIndex;
				motorcycleDiyFrameItemData.IsDefault = item == defaultFrameId;
				list.Add(motorcycleDiyFrameItemData);
			}
		}
		return list;
	}

	private int SortFrameItemFunc(MotorcycleDiyFrameItemData dataA, MotorcycleDiyFrameItemData dataB)
	{
		int num = ((!dataA.IsDefault) ? 1 : 0);
		int num2 = ((!dataB.IsDefault) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		EOutLookState frameState = MotorcycleDiyModel.Instance.GetFrameState(dataA.ItemId);
		EOutLookState frameState2 = MotorcycleDiyModel.Instance.GetFrameState(dataB.ItemId);
		if (frameState != frameState2)
		{
			return frameState - frameState2;
		}
		int num3 = (MotorcycleDiyModel.Instance.CheckRedDotInViewOpenCache(dataA.ItemId) ? 1 : 0);
		int num4 = (MotorcycleDiyModel.Instance.CheckRedDotInViewOpenCache(dataB.ItemId) ? 1 : 0);
		if (num3 != num4)
		{
			return num4 - num3;
		}
		int qualityId = dataA.QualityId;
		int qualityId2 = dataB.QualityId;
		if (qualityId != qualityId2)
		{
			return qualityId2 - qualityId;
		}
		int sortIndex = dataA.SortIndex;
		return dataB.SortIndex - sortIndex;
	}

	private void RefreshScrollViewByData(bool isNeedRefresh)
	{
		if (isNeedRefresh)
		{
			MotorcycleDiyModel.Instance.CollectRedDotOnViewOpen(EOutlookType.Frame);
			List<MotorcycleDiyFrameItemData> frameDataList = GetFrameItemDataList();
			frameDataList.Sort(SortFrameItemFunc);
			CachedFrameDataList = frameDataList;
			FrameScrollView.RefreshByData(frameDataList, keepContentPosition: true, () =>
			{
				AutoSelectGridByDataList(frameDataList);
			});
		}
		else
		{
			FrameScrollView.RefreshByData(CachedFrameDataList, keepContentPosition: true);
		}
	}

	private void AutoSelectGridByDataList(List<MotorcycleDiyFrameItemData> frameDataList)
	{
		int gridIndex = 0;
		int selectFrameId = 0;
		int selectedFrameId = MotorcycleDiyModel.Instance.GetSelectedFrameId();
		if (selectedFrameId != 0)
		{
			selectFrameId = selectedFrameId;
		}
		else
		{
			selectFrameId = MotorcycleDiyModel.Instance.GetEquippedFrameId();
		}
		int num = frameDataList.FindIndex((MotorcycleDiyFrameItemData frameData) => frameData.ItemId == selectFrameId);
		if (num >= 0)
		{
			gridIndex = num;
		}
		if (!FrameScrollView.IsGridDisplaying(gridIndex))
		{
			FrameScrollView.ScrollToGridIndex(gridIndex, playGridAnim: false);
		}
		FrameScrollView.DeselectCurrentGridProxy();
		FrameScrollView.SelectGridProxy(gridIndex);
	}

	private void OnFrameInfoUpdate()
	{
		MotorcycleDiyModel.Instance.CollectRedDotOnViewOpen(EOutlookType.Frame);
		RefreshScrollViewByData(isNeedRefresh: false);
	}

	private void OnClickFrame(int frameId, UUIExtendToggle toggle, UUIItem newItem)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		EOutLookState frameState = MotorcycleDiyModel.Instance.GetFrameState(frameId);
		if (frameState == EOutLookState.IsBan)
		{
			toggle.SetToggleState((EToggleState)0, false, false, false);
			(string, string)? banTips = MotorcycleDiyModel.Instance.GetBanTips(EOutlookType.Frame, frameId);
			if (banTips.HasValue)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorDIYWarning01", banTips.Value.Item1, banTips.Value.Item2);
			}
			return;
		}
		if (MotorcycleDiyModel.Instance.IsEquipFrameLockedByPlayer() && frameState == EOutLookState.CanEquipped)
		{
			toggle.SetToggleState((EToggleState)0, false, false, false);
			ScrollingTipsController.Instance.ShowTipsByTextId("MotorDIYWarning02");
			return;
		}
		if (CurrentSelectToggle != null)
		{
			CurrentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelectToggle.SetToggleState((EToggleState)1, false, false, false);
		UiViewSequence.StopSequenceByKey("Switch");
		UiViewSequence.PlaySequencePurely("Switch");
		List<int> selectedStickerIdList = MotorcycleDiyModel.Instance.GetSelectedStickerIdList();
		List<int> selectedDecorationIdList = MotorcycleDiyModel.Instance.GetSelectedDecorationIdList();
		MotorcycleUiModelParam param = new MotorcycleUiModelParam
		{
			FrameId = frameId,
			StickerIds = selectedStickerIdList.ToArray(),
			DecorationIds = selectedDecorationIdList.ToArray()
		};
		MotorcycleUiModelUtil.Instance.LoadMotorByParam(GetModelHandle?.Invoke(), param);
		MotorcycleDiyModel.Instance.SetSelectFrame(frameId);
		if (frameState == EOutLookState.CanEquipped)
		{
			MotorcycleDiyController.Instance.EquipMotorFrameRequest(frameId);
		}
		OnSelectItemClick?.Invoke(EOutlookType.Frame, 0, frameId);
		EventSystem.Instance.Emit(EEventName.MotorDiyInfoRedDotUpdate);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		RefreshScrollViewByData(isNeedRefresh: false);
		UUIItem item = GetItem(5);
		UUIItem item2 = GetItem(9);
		UUIItem item3 = GetItem(7);
		UUIText text = GetText(10);
		UUIButtonComponent button = GetButton(8);
		UUIText text2 = GetText(11);
		UUIText text3 = GetText(4);
		UUIText text4 = GetText(6);
		item.SetUIActive(false);
		item2.SetUIActive(false);
		item3.SetUIActive(false);
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(frameId);
		if (!motorFrameConfig.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		MotorFrame value = motorFrameConfig.Value;
		instance.SetLocalTextNew(text4, value.SubTitle);
		LguiUtil instance2 = LguiUtil.Instance;
		value = motorFrameConfig.Value;
		instance2.SetLocalTextNew(text3, value.Title);
		item.SetUIActive(frameState == EOutLookState.IsLock);
		value = motorFrameConfig.Value;
		int[] itemAccessArray = value.GetItemAccessArray();
		if (itemAccessArray == null || itemAccessArray.Length == 0)
		{
			return;
		}
		int num = itemAccessArray[0];
		if (num != 0)
		{
			Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(num);
			if (accessPathConfig.HasValue)
			{
				JumpId = num;
				AccessPath value2 = accessPathConfig.Value;
				ESkipName skipName = (ESkipName)value2.SkipName;
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(skipName != ESkipName.NoSkip && frameState == EOutLookState.IsLock);
				item3.SetUIActive(frameState == EOutLookState.IsLock);
				item2.SetUIActive(skipName == ESkipName.NoSkip && frameState == EOutLookState.IsLock);
				LguiUtil instance3 = LguiUtil.Instance;
				value2 = accessPathConfig.Value;
				instance3.SetLocalTextNew(text, value2.Description);
				LguiUtil instance4 = LguiUtil.Instance;
				value2 = accessPathConfig.Value;
				instance4.SetLocalTextNew(text2, value2.Description);
			}
		}
	}

	private void OnBtnJumpClick()
	{
		if (JumpId > 0)
		{
			SkipTaskManager.RunByConfigId(JumpId);
		}
	}
}
