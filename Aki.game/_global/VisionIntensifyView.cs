using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionIntensifyView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		Item,
		MountItem,
		Bg
	}

	private const int VISION_INTENSIFY_HELPID = 32;

	protected TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	private readonly List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private int CurrentUniqueId;

	private int CurrentRoleId;

	private readonly List<int> CurrencyItemList = new List<int>();

	private int CurSelectTabIndex;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(GetItem(0), data, CloseClick);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(1));
		TabComponent.SetHelpButtonShowState(state: true);
		TabComponent.SetCanChange(CanToggleChange);
		GetItem(2).SetUIActive(false);
		EventSystem.Instance.Emit(EEventName.OnVisionIntensifyViewShow, p1: true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.RefreshVisionIntensifyViewBackBtnState, OnRefreshVisionIntensifyViewBackBtnState);
		EventSystem.Instance.Add(EEventName.PhantomLevelUp, (Action)OnVisionLevelUp);
		EventSystem.Instance.Add<int, int>(EEventName.OnPhantomStackMerge, OnPhantomStackMerge);
		EventSystem.Instance.Add(EEventName.OnClickVisionIntensifyItemJump, (Action)OnClickVisionIntensifyItemJump);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshVisionIntensifyViewBackBtnState, (Delegate)new Action<bool>(OnRefreshVisionIntensifyViewBackBtnState));
		EventSystem.Instance.Remove(EEventName.PhantomLevelUp, (Action)OnVisionLevelUp);
		EventSystem.Instance.Remove(EEventName.OnPhantomStackMerge, (Delegate)new Action<int, int>(OnPhantomStackMerge));
		EventSystem.Instance.Remove(EEventName.OnClickVisionIntensifyItemJump, (Action)OnClickVisionIntensifyItemJump);
	}

	private void OnPhantomStackMerge(int mergedIncrId, int representativeIncrId)
	{
		if (CurrentUniqueId == mergedIncrId && PhantomBattleModel.Instance.GetPhantomBattleData(representativeIncrId) != null)
		{
			CurrentUniqueId = representativeIncrId;
			if (OpenParam is VisionIntensifyViewPassData visionIntensifyViewPassData)
			{
				visionIntensifyViewPassData.UniqueId = representativeIncrId;
			}
		}
	}

	private void OnRefreshVisionIntensifyViewBackBtnState(bool state)
	{
		TabComponent.SetCloseBtnShowState(state);
	}

	private void OnClickVisionIntensifyItemJump()
	{
		TabComponent.SelectToggleByIndex(1);
	}

	private void OnVisionLevelUp()
	{
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(CurrentUniqueId);
		if (phantomBattleData != null && phantomBattleData.GetQuality() > 2)
		{
			RefreshTabUnlockState();
		}
	}

	protected bool CanToggleChange(int index, bool? _)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab tabData = TabDataList[index];
		if (VisionDefine.tabViewWithLock != null && VisionDefine.tabViewWithLock.Contains(tabData.ChildViewName))
		{
			(bool, string) tuple = CheckTabIfUnlock(tabData);
			if (!tuple.Item1 && tuple.Item2 != null)
			{
				GenericPromptController.Instance.ShowPromptByCode(tuple.Item2);
			}
			return tuple.Item1;
		}
		return true;
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new VisionTabItem();
	}

	private (bool IsUnlocked, string? Message) CheckTabIfUnlock(UiDynamicTab tabData)
	{
		if (tabData.ChildViewName == EUiTabViewName.VisionIdentifyView)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(CurrentUniqueId);
			if (phantomBattleData == null)
			{
				return (IsUnlocked: false, Message: ETextKey.VisionIdentifyLock.ToString());
			}
			int subPropUnlockLevel = phantomBattleData.GetSubPropUnlockLevel(0);
			bool flag = phantomBattleData.GetPhantomLevel() >= subPropUnlockLevel;
			if (flag)
			{
				EventSystem.Instance.Emit(EEventName.VisionIntensifyTabOpen);
			}
			return (IsUnlocked: flag, Message: flag ? null : ETextKey.VisionIdentifyLock.ToString());
		}
		if (tabData.ChildViewName == EUiTabViewName.VisionRefineTabView)
		{
			if (!FunctionModel.Instance.IsOpen(tabData.FunctionId))
			{
				return (IsUnlocked: false, Message: ETextKey.VisionRefineNotOpen.ToString());
			}
			return (IsUnlocked: true, Message: (1 != 0) ? null : ETextKey.VisionRefineConditionUnfit.ToString());
		}
		return (IsUnlocked: true, Message: null);
	}

	protected override void OnBeforePlayCloseSequence()
	{
		UiTabViewBase currentTabView = TabViewComponent.GetCurrentTabView();
		if (currentTabView != null)
		{
			new UiSequencePlayer(currentTabView.GetRootItem()).PlaySequence("Close");
		}
	}

	private void ToggleCallBack(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		TabViewComponent.GetCurrentTabView()?.HideUiTabView(fromToggle: false);
		SetCurrencyItemList(eUiTabViewName);
		object extraParams = CreateExtraParams(eUiTabViewName);
		TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex, extraParams);
		TabComponent.SetHelpButtonCallBack(OnClickHelpButton);
		HandleVisionSkeletal(eUiTabViewName);
		CurSelectTabIndex = index;
	}

	private void HandleVisionSkeletal(EUiTabViewName viewName)
	{
		if (viewName == EUiTabViewName.VisionRefineTabView)
		{
			DestroyVisionSkeletal();
		}
		else
		{
			ShowVisionSkeletal();
		}
	}

	private void ShowVisionSkeletal()
	{
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			if (!UiSceneManager.Instance.HasVisionSkeletalHandle())
			{
				UiSceneManager.Instance.InitVisionSkeletalHandle();
			}
			SkeletalObserverHandle visionSkeletalHandle = UiSceneManager.Instance.GetVisionSkeletalHandle();
			if (visionSkeletalHandle != null)
			{
				PhantomBattleController.Instance.SetMeshShow(phantomItemDataByUniqueId.GetConfigId(useSkin: true), null, visionSkeletalHandle);
			}
		}
	}

	private void DestroyVisionSkeletal()
	{
		UiSceneManager.Instance.DestroyVisionSkeletalHandle();
	}

	public object? CreateExtraParams(EUiTabViewName viewName)
	{
		object obj = null;
		if (viewName == EUiTabViewName.VisionRefineTabView)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(CurrentUniqueId);
			EVisionRefineRefineType value = EVisionRefineRefineType.Main;
			if (phantomBattleData == null || phantomBattleData.GetVisionIfCanRefine(EVisionRefineRefineType.Sub))
			{
				value = EVisionRefineRefineType.Sub;
			}
			List<AttrRecommendInfo> recommendRefineSubList = VisionRecommendModel.Instance.GetRoleCostAttrRecommendInfo(CurrentRoleId, phantomBattleData?.GetCost() ?? 0)?.GetSubAttrRecommendInfo();
			return new VisionRefineTabViewParam
			{
				ViewState = ERefineViewState.Attribute,
				RefineType = value,
				UniqueId = CurrentUniqueId,
				ActiveCaptionItem = false,
				SlotInteractive = false,
				ResultShowTips = false,
				IsSingleMode = true,
				CurrencyChangeCallback = (int[] itemIdList) =>
				{
					//IL_000e: Unknown result type (might be due to invalid IL or missing references)
					List<int> currencyItemList = new List<int>(itemIdList);
					TabComponent.SetCurrencyItemList(currencyItemList);
				},
				RecommendRefineSubList = recommendRefineSubList
			};
		}
		return CurrentUniqueId;
	}

	public void SetCurrencyItemList(EUiTabViewName viewName)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		CurrencyItemList.Clear();
		if (viewName != EUiTabViewName.VisionRefineTabView)
		{
			CurrencyItemList.Add(2);
			TabComponent.SetCurrencyItemList(CurrencyItemList);
		}
	}

	private void OnClickHelpButton()
	{
		HelpController.Instance.OpenHelpById(32);
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	protected void CloseClick()
	{
		CloseMe();
	}

	protected override void OnHandleLoadScene()
	{
		EUiTabViewName? currentTabViewName = TabViewComponent.GetCurrentTabViewName();
		if (currentTabViewName.HasValue)
		{
			HandleVisionSkeletal(currentTabViewName.Value);
		}
	}

	protected override void OnHandleReleaseScene()
	{
		DestroyVisionSkeletal();
	}

	protected override void OnBeforeShow()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleModel.Instance?.AddNeedCameraFocusMethodDisableViewCount();
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(ViewInfo.Name);
		foreach (UiDynamicTab item in viewTabList)
		{
			TabDataList.Add(item);
		}
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(CurrentUniqueId);
		if (phantomBattleData != null)
		{
			bool flag = FunctionModel.Instance.IsOpen(10001004);
			int num = 0;
			num = ((phantomBattleData.GetQuality() <= 2 || !flag) ? 1 : viewTabList.Count);
			Dictionary<int, CommonTabItem> dictionary = TabComponent?.GetTabItemMap();
			if (dictionary != null && num != dictionary.Count)
			{
				CurSelectTabIndex = 0;
			}
			TabComponent?.RefreshTabItemByLength(num, RefreshTabCallBack);
		}
	}

	private void RefreshTabUnlockState()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, CommonTabItem> dictionary = TabComponent?.GetTabItemMap();
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, CommonTabItem> item in dictionary)
		{
			int key = item.Key;
			CommonTabItem value = item.Value;
			UiDynamicTab tabData = TabDataList[key];
			if (VisionDefine.tabViewWithLock == null || !VisionDefine.tabViewWithLock.Contains(tabData.ChildViewName))
			{
				continue;
			}
			(bool IsUnlocked, string? Message) state = CheckTabIfUnlock(tabData);
			if (state.IsUnlocked)
			{
				value.SetToggleStateForce((EToggleState)0, bFire: false);
				continue;
			}
			value.SetToggleStateForce((EToggleState)2, bFire: false);
			value.SetCanClickWhenDisable(state: true);
			value.SetOnUndeterminedClick(() =>
			{
				if (state.Message != null)
				{
					GenericPromptController.Instance.ShowPromptByCode(state.Message);
				}
			});
		}
	}

	private void RefreshTabCallBack()
	{
		RefreshTabUnlockState();
		TabComponent.SelectToggleByIndex(CurSelectTabIndex, bIgnored: true);
		TabViewComponent.SetCurrentTabViewState(bShow: true);
		BindRedDot();
		EventSystem.Instance.Emit(EEventName.RefreshVisionIdentifyRedPoint, CurrentUniqueId);
	}

	private void BindRedDot()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		int num = -1;
		for (int i = 0; i < TabDataList.Count; i++)
		{
			UiDynamicTab val = TabDataList[i];
			if (val.ChildViewName == EUiTabViewName.VisionIdentifyView.ToString())
			{
				num = i;
				break;
			}
		}
		if (num > 0)
		{
			TabComponent.GetTabItemByIndex(num)?.BindRedDot(ERedDotName.VisionIdentifyTab, CurrentUniqueId);
		}
	}

	private void UnBindRedDot()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		int num = -1;
		for (int i = 0; i < TabDataList.Count; i++)
		{
			UiDynamicTab val = TabDataList[i];
			if (val.ChildViewName == EUiTabViewName.VisionIdentifyView.ToString())
			{
				num = i;
				break;
			}
		}
		if (num > 0)
		{
			TabComponent.GetTabItemByIndex(num)?.UnBindRedDot();
		}
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
		PhantomBattleModel.Instance?.ReduceNeedCameraFocusMethodDisableViewCount();
	}

	protected override void OnAfterHide()
	{
		TabViewComponent.GetCurrentTabView()?.HideUiTabView(fromToggle: false);
	}

	protected override void OnBeforeCreate()
	{
		if (OpenParam is VisionIntensifyViewPassData visionIntensifyViewPassData)
		{
			CurrentUniqueId = visionIntensifyViewPassData.UniqueId;
			CurrentRoleId = visionIntensifyViewPassData.RoleId;
		}
	}

	protected override void OnBeforeDestroy()
	{
		TabViewComponent.DestroyTabViewComponent();
		TabComponent.Destroy();
		EventSystem.Instance.Emit(EEventName.OnVisionIntensifyViewShow, p1: false);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		int num = int.Parse(configParams[0]);
		int index = -1;
		for (int i = 0; i < TabDataList.Count; i++)
		{
			UiDynamicTab val = TabDataList[i];
			if (val.Id == num)
			{
				index = i;
				break;
			}
		}
		UUIItem val2 = TabComponent.GetTabItemByIndex(index)?.GetRootItem();
		if (val2 != null)
		{
			return new UUIItem[2] { val2, val2 };
		}
		Log.Instance.Error((ELogModule)50, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}

	public int GetCurrentUniqueId()
	{
		return CurrentUniqueId;
	}
}
