using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class UiNavigationViewHandle
{
	public readonly int TagId;

	public readonly string ViewName;

	private readonly OrderedDictionary<int, TsUiNavigationPanelConfig> PanelConfigMap = new OrderedDictionary<int, TsUiNavigationPanelConfig>();

	public readonly TsUiNavigationPanelConfig? MainPanel;

	private TsUiNavigationPanelConfig? CurrentPanel;

	private TsUiNavigationPanelConfig? CurrentAddPanel;

	private TsUiNavigationBehaviorListener? FocusListener;

	private bool IsInController = true;

	private bool IsActive = true;

	private bool IsUsable = true;

	private readonly Dictionary<TsUiNavigationPanelConfig, TsUiNavigationBehaviorListener> NonIndependentPanelFocusCache = new Dictionary<TsUiNavigationPanelConfig, TsUiNavigationBehaviorListener>();

	private readonly NavigationScrollbarData ScrollBallData;

	private EViewHandleState StateInternal = EViewHandleState.None;

	private bool ResetCurrentPanelDirty;

	private bool SkipMainPanelFallbackOnce;

	private readonly Stat StatsObject = Stat.Create("UiNavigationViewHandle", "", "");

	private bool RefreshScrollDataDirty;

	private bool RefreshHotKeyDirty;

	private bool RefreshHotKeyTextIdDirty;

	private bool RefreshNavigationDirty;

	private int RefreshListenerInstanceId;

	private bool IsRefreshNavigationSwallowed;

	private TsUiNavigationBehaviorListener? SwitchNavigationFocusListener;

	private GamepadControlMouse? GamepadControlInternal;

	private NavigationDynamicScrollViewFindContext? DynamicScrollViewNavigationContext;

	public EViewHandleState State
	{
		get
		{
			return StateInternal;
		}
		set
		{
			_ = StateInternal != value;
			StateInternal = value;
		}
	}

	public bool IsListenerCanFocusByPanelConfig => UiNavigationViewManager.Instance.CanFocusViewHandle(this);

	public bool IsWaitToFindDynamicGrid => DynamicScrollViewNavigationContext != null;

	public UiNavigationViewHandle(int tagId, TsUiNavigationPanelConfig panelConfig)
	{
		TagId = tagId;
		ViewName = panelConfig.ViewName;
		MainPanel = panelConfig;
		CurrentPanel = panelConfig;
		ScrollBallData = new NavigationScrollbarData();
		InitGamepadControlMouse();
	}

	private void ResetState()
	{
		State = EViewHandleState.None;
		if (FocusListener != null)
		{
			UiNavigationNewController.Instance.SwitchNavigationFocus(null);
		}
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			value.GetPanelHandle()?.ResetGroupConfigMemory();
		}
	}

	public int GetDepth()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentPanel == null || !((UnrealObject)CurrentPanel).IsValid() || !((ULGUIBehaviour)CurrentPanel).RootUIComp.IsValid(false, false))
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "查找对象深度索引异常,对象无效", new ReadOnlySpan<(string, object)>(("ViewName", (object)ViewName)));
			return 0;
		}
		return ((ULGUIBehaviour)CurrentPanel).RootUIComp.Get().GetFlattenHierarchyIndex();
	}

	private bool HasNavigation()
	{
		return State == EViewHandleState.HasNavigation;
	}

	private bool NeedFindAgain()
	{
		if (!(State == EViewHandleState.NavigateNext))
		{
			return State == EViewHandleState.None;
		}
		return true;
	}

	public bool HasNavigationButDisActive()
	{
		return State == EViewHandleState.HasNavigationButDisActive;
	}

	public bool IsNonNavigation()
	{
		return State == EViewHandleState.NonNavigation;
	}

	public void SetIsInController(bool value)
	{
		if (IsInController != value)
		{
			IsInController = value;
			UpdateAllHotKeyVisibleMode();
			if (!value)
			{
				PauseNavigation();
			}
		}
	}

	public void ResetStateIfNullFocus()
	{
		if (FocusListener == null && IsNonNavigation())
		{
			State = EViewHandleState.None;
		}
	}

	public void SetIsUsable(bool value)
	{
		IsUsable = value;
		if (!value)
		{
			ResetState();
		}
		UiNavigationViewManager.Instance.MarkCalculateCurrentPanelDirty();
	}

	public bool GetIsUsable()
	{
		return IsUsable;
	}

	public void SetIsActive(bool value)
	{
		if (IsActive != value)
		{
			IsActive = value;
			UiNavigationViewManager.Instance.MarkCalculateCurrentPanelDirty();
		}
	}

	public bool GetIsActive()
	{
		return IsActive;
	}

	public TsUiNavigationBehaviorListener GetFocusListener()
	{
		return FocusListener;
	}

	public List<TsUiNavigationBehaviorListener> GetActiveListenerListByTag(string tag)
	{
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			foreach (TsUiNavigationBehaviorListener item in value.GetListenerListByTag(tag))
			{
				if (item.IsListenerActive())
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public TsUiNavigationBehaviorListener? GetActiveListenerByTag(string tag)
	{
		if (!(tag == "tag1"))
		{
			return GetActiveListenerByNormalTag(tag);
		}
		return GetActiveListenerByExitTag();
	}

	private TsUiNavigationBehaviorListener? GetActiveListenerByNormalTag(string tag)
	{
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			foreach (TsUiNavigationBehaviorListener item in value.GetListenerListByTag(tag))
			{
				if (item.IsListenerActive())
				{
					return item;
				}
			}
		}
		return null;
	}

	private TsUiNavigationBehaviorListener? GetActiveListenerByExitTag()
	{
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			foreach (TsUiNavigationBehaviorListener item in value.GetPanelHandle().GetListenerSet())
			{
				if (item.IsListenerActive() && item.TagArray.Contains("tag1"))
				{
					list.Add(item);
				}
			}
		}
		list.Sort((TsUiNavigationBehaviorListener aListener, TsUiNavigationBehaviorListener bListener) => (aListener.ExitTagPriority >= bListener.ExitTagPriority) ? 1 : (-1));
		if (list.Count <= 0)
		{
			return null;
		}
		return list[0];
	}

	public NavigationGroup? GetActiveNavigationGroupByNameCheckAll(string groupName)
	{
		NavigationGroup navigationGroup = null;
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			navigationGroup = value.GetNavigationGroup(groupName);
			if (UiNavigationLogic.HasActiveListenerInGroup(navigationGroup))
			{
				return navigationGroup;
			}
		}
		return navigationGroup;
	}

	public NavigationGroup? GetNavigationGroupByName(string groupName)
	{
		return CurrentPanel?.GetNavigationGroup(groupName);
	}

	private void FindSuitablePanel()
	{
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			if (value.IsInActive)
			{
				CurrentPanel = value;
				break;
			}
		}
	}

	public void AddPanelConfig(int tagId, TsUiNavigationPanelConfig panelConfig)
	{
		panelConfig.SetViewHandle(this);
		PanelConfigMap[tagId] = panelConfig;
		UpdateHotKeyVisibleMode(panelConfig);
		SetCurrentAddPanel(panelConfig);
		SkipMainPanelFallbackOnce = false;
	}

	public void DeletePanelConfig(int tagId)
	{
		if (!PanelConfigMap.Remove(tagId, out TsUiNavigationPanelConfig value))
		{
			return;
		}
		NonIndependentPanelFocusCache.Remove(value);
		if (CurrentPanel == value)
		{
			CurrentPanel = null;
			FocusListener = null;
			FindSuitableNavigation(isDefault: false);
		}
		if (CurrentAddPanel == value)
		{
			CurrentAddPanel = null;
			if (FocusListener?.PanelConfig == value)
			{
				FocusListener = null;
				FindSuitableNavigation(isDefault: false);
			}
		}
		value.SetViewHandle(null);
		DeleteScrollData(value.TsScrollBarGroup);
	}

	public OrderedDictionary<int, TsUiNavigationPanelConfig> GetPanelConfigMap()
	{
		return PanelConfigMap;
	}

	public TsUiNavigationPanelConfig? GetPanelConfigByType(ESpecialPanelHandleDefine type)
	{
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			if (value.GetPanelHandle().GetType() == type)
			{
				return value;
			}
		}
		return null;
	}

	public TsUiNavigationPanelConfig GetCurrentPanel()
	{
		return CurrentPanel;
	}

	public void ClearPanelConfig()
	{
		PanelConfigMap.Clear();
		NonIndependentPanelFocusCache.Clear();
		GamepadControlInternal?.Clear();
		CurrentPanel = null;
	}

	public void SetCurrentAddPanel(TsUiNavigationPanelConfig panelConfig)
	{
		CurrentAddPanel = panelConfig;
		UiNavigationGlobalData.NeedRefreshPanelId = TagId;
	}

	public bool HasAnyPanelActive()
	{
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			if (value.IsInActive)
			{
				return true;
			}
		}
		return false;
	}

	private void ResumeNavigation()
	{
		TsUiNavigationBehaviorListener focusListener = FocusListener;
		if (focusListener != null && ((UnrealObject)focusListener).IsValid() && focusListener.GetScrollOrLayoutActor() != null && focusListener.IsInScrollOrLayoutAnimation())
		{
			NavigationGroup navigationGroup = focusListener.GetNavigationGroup();
			if (navigationGroup == null || navigationGroup.WaitScrollAnimation)
			{
				return;
			}
		}
		ScrollBallData.ResumeLastListener();
		TsUiNavigationBehaviorListener resumeListener = GetResumeListener();
		if (resumeListener != null)
		{
			State = EViewHandleState.HasNavigation;
			UiNavigationNewController.Instance.SwitchNavigationFocus(resumeListener);
		}
		else
		{
			State = EViewHandleState.None;
			FocusListener = null;
		}
	}

	private bool HasOtherActiveSubPanel()
	{
		TsUiNavigationPanelConfig tsUiNavigationPanelConfig = FocusListener?.PanelConfig;
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			if (value != tsUiNavigationPanelConfig && value != MainPanel && value.IsInActive)
			{
				return true;
			}
		}
		return false;
	}

	private TsUiNavigationBehaviorListener? GetResumeListener()
	{
		TsUiNavigationBehaviorListener? focusListener = FocusListener;
		if (focusListener == null || !((UnrealObject)focusListener).IsValid())
		{
			return null;
		}
		if (FocusListener.IsInScrollOrLayoutCanFocus())
		{
			if (FocusListener.ScrollProxy != null && FocusListener.ScrollProxy.HasMultiTemplateScrollView())
			{
				return FocusListener.ScrollProxy?.GetCurrentFocusListenerInMultiTemplateScrollView();
			}
			return FocusListener;
		}
		NavigationGroup navigationGroup = FocusListener.GetNavigationGroup();
		AActor scrollOrLayoutActor = FocusListener.GetScrollOrLayoutActor();
		int i = 0;
		for (int count = navigationGroup.ListenerList.Count; i < count; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = navigationGroup.ListenerList[i];
			if (tsUiNavigationBehaviorListener.IsScrollOrLayoutActor() && (scrollOrLayoutActor == null || tsUiNavigationBehaviorListener.GetScrollOrLayoutActor() == scrollOrLayoutActor) && tsUiNavigationBehaviorListener.IsInScrollOrLayoutCanFocus())
			{
				return tsUiNavigationBehaviorListener;
			}
		}
		if (FocusListener.IsListenerActive())
		{
			return FocusListener;
		}
		return null;
	}

	private void PauseNavigation()
	{
		if (HasNavigation())
		{
			State = EViewHandleState.HasNavigationButDisActive;
			UiNavigationModel.Instance?.SetCursorFollowItem(null);
			FocusListener?.ScrollProxy?.RecordFocusListenerIndexInMultiTemplateScrollView();
		}
	}

	public void FindDefaultNavigation()
	{
		if (SwitchNavigationFocusListener == null)
		{
			if (HasNavigationButDisActive())
			{
				ResumeNavigation();
			}
			else if (NeedFindAgain())
			{
				FindSuitableNavigation(isDefault: true);
			}
		}
	}

	private TsUiNavigationBehaviorListener? TryRestoreNonIndependentPanelFocus()
	{
		foreach (var (tsUiNavigationPanelConfig2, tsUiNavigationBehaviorListener2) in NonIndependentPanelFocusCache)
		{
			if (tsUiNavigationPanelConfig2.IsInActive)
			{
				NonIndependentPanelFocusCache.Remove(tsUiNavigationPanelConfig2);
				if (((UnrealObject)tsUiNavigationBehaviorListener2).IsValid() && (tsUiNavigationBehaviorListener2.IsInScrollOrLayoutCanFocus() || tsUiNavigationBehaviorListener2.IsListenerActive()))
				{
					return tsUiNavigationBehaviorListener2;
				}
			}
		}
		return null;
	}

	public void FindSuitableNavigation(bool isDefault)
	{
		TsUiNavigationPanelConfig? mainPanel = MainPanel;
		if (mainPanel != null && mainPanel.IsGamepadControlMouse)
		{
			return;
		}
		if (CurrentPanel == null || ResetCurrentPanelDirty)
		{
			ResetCurrentPanelDirty = false;
			FindSuitablePanel();
		}
		if (CurrentPanel == null)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "找不到合适的导航面板", new ReadOnlySpan<(string, object)>(("ViewName", (object)ViewName)));
			return;
		}
		if (FocusListener != null)
		{
			State = EViewHandleState.HasNavigation;
			return;
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = TryRestoreNonIndependentPanelFocus();
		if (tsUiNavigationBehaviorListener != null)
		{
			State = EViewHandleState.HasNavigation;
			UiNavigationNewController.Instance.SwitchNavigationFocus(tsUiNavigationBehaviorListener);
			return;
		}
		CurrentPanel.FindSuitableNavigation(isDefault);
		if (IsNonNavigation())
		{
			MarkRefreshHotKeyDirty();
			FindNavigationInAllPanel(CurrentPanel, isDefault);
		}
	}

	public void FindAddPanelConfigNavigation()
	{
		if (!IsNonNavigation() || CurrentAddPanel == null)
		{
			return;
		}
		if (!CurrentAddPanel.Independent)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = TryRestoreNonIndependentPanelFocus();
			if (tsUiNavigationBehaviorListener != null)
			{
				State = EViewHandleState.HasNavigation;
				UiNavigationNewController.Instance.SwitchNavigationFocus(tsUiNavigationBehaviorListener);
				return;
			}
		}
		CurrentAddPanel.FindSuitableNavigation(isDefault: false);
		if (IsNonNavigation())
		{
			FindNavigationInAllPanel(CurrentAddPanel, isDefault: false);
		}
	}

	public void NotifyWaitingScrollPanelHidden()
	{
		SkipMainPanelFallbackOnce = true;
	}

	private void FindNavigationInAllPanel(TsUiNavigationPanelConfig excludePanelConfig, bool isDefault)
	{
		if (SkipMainPanelFallbackOnce)
		{
			SkipMainPanelFallbackOnce = false;
			State = EViewHandleState.NavigateNext;
			return;
		}
		if (excludePanelConfig.FirstFindFromSubPanelWhenFindNone)
		{
			foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
			{
				if (value != excludePanelConfig && value != MainPanel)
				{
					if (!IsNonNavigation())
					{
						break;
					}
					value.FindSuitableNavigation(isDefault);
				}
			}
			if (IsNonNavigation())
			{
				MainPanel?.FindSuitableNavigation(isDefault);
			}
			return;
		}
		foreach (TsUiNavigationPanelConfig value2 in PanelConfigMap.Values)
		{
			if (value2 != excludePanelConfig)
			{
				if (!IsNonNavigation())
				{
					break;
				}
				value2.FindSuitableNavigation(isDefault);
			}
		}
	}

	public void NotifySuitableNavigation(FindNavigationResult result)
	{
		if (result.IsFindNavigation())
		{
			State = EViewHandleState.HasNavigation;
			UiNavigationNewController.Instance.SwitchNavigationFocus(result.Listener);
		}
		else if (result.IsNotFindNavigation())
		{
			if (IsUsable)
			{
				State = EViewHandleState.NonNavigation;
				UiNavigationNewController.Instance.SwitchNavigationFocus(result.Listener);
			}
			else
			{
				ResetState();
			}
		}
		else
		{
			if (FocusListener != null)
			{
				UiNavigationNewController.Instance.SwitchNavigationFocus(result.Listener);
			}
			State = EViewHandleState.NavigateNext;
		}
	}

	public void MarkRefreshScrollDataDirty()
	{
		RefreshScrollDataDirty = true;
	}

	private void RefreshScrollData()
	{
		if (!RefreshScrollDataDirty)
		{
			return;
		}
		RefreshScrollDataDirty = false;
		List<NavigationGroup> list = new List<NavigationGroup>();
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			if (value.TsScrollBarGroup != null)
			{
				list.Add(value.TsScrollBarGroup);
			}
		}
		AddScrollData(list);
		MarkRefreshHotKeyDirty();
	}

	private void AddScrollData(List<NavigationGroup> groupArray)
	{
		ScrollBallData.AddScrollbar(groupArray);
	}

	private void DeleteScrollData(NavigationGroup? group)
	{
		ScrollBallData.DeleteScrollbar(group);
	}

	public void FindNextScrollData()
	{
		ScrollBallData?.FindNextScrollbar();
	}

	public void TryFindScrollData()
	{
		ScrollBallData?.TryFindScrollbar();
	}

	public NavigationScrollbarData GetScrollbarData()
	{
		return ScrollBallData;
	}

	public void UpdateFocus(TsUiNavigationBehaviorListener? listener)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (HasGamepadControlMouse())
		{
			return;
		}
		bool flag = FocusListener == listener;
		if (FocusListener != null && !flag)
		{
			FocusListener.ResetNavigationState();
		}
		TsUiNavigationBehaviorListener focusListener = FocusListener;
		if (focusListener != null && focusListener.PanelConfig != null && !FocusListener.PanelConfig.Independent && FocusListener.PanelConfig.NeedCacheListener)
		{
			NonIndependentPanelFocusCache[FocusListener.PanelConfig] = FocusListener;
		}
		FocusListener = listener;
		if (listener != null)
		{
			CurrentPanel = listener.PanelConfig;
		}
		if (IsInController)
		{
			if (UiNavigationModel.Instance.IsOpenLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("DisplayName", (listener != null) ? ((ULGUIBehaviour)listener).RootUIComp.Get().displayName : null);
				buffer[1] = ("ViewName", ViewName);
				buffer[2] = ("Path", (listener != null) ? UiNavigationUtil.GetFullPathOfActor(((UActorComponent)listener).GetOwner()) : "");
				instance.Info((ELogModule)152, (ELogAuthor)10, "设置当前的导航对象", (ReadOnlySpan<(string, object)>)buffer);
			}
			UiNavigationLogic.UpdateNavigationListener(listener);
			if (listener != null)
			{
				State = EViewHandleState.HasNavigation;
				listener.ActiveNavigationState(flag);
			}
		}
		MarkRefreshHotKeyDirty();
	}

	public void ResetNavigationListener()
	{
		ResetState();
		MarkResetCurrentPanelDirty();
		ClearDynamicScrollViewNavigationContext();
	}

	public void MarkResetCurrentPanelDirty()
	{
		ResetCurrentPanelDirty = true;
	}

	public void UpdateHotKeyVisibleMode(TsUiNavigationPanelConfig panelConfig)
	{
		if (IsInController)
		{
			panelConfig.SetHotKeyVisibleMode(HotKeyViewDefine.ELogicMode.BlockView, active: true);
		}
		else
		{
			panelConfig.SetHotKeyVisibleMode(HotKeyViewDefine.ELogicMode.BlockView, active: false);
		}
		MarkRefreshHotKeyDirty();
	}

	public void UpdateAllHotKeyVisibleMode()
	{
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			UpdateHotKeyVisibleMode(value);
		}
	}

	private void RefreshHotKeyComponents()
	{
		if (!RefreshHotKeyDirty)
		{
			return;
		}
		RefreshHotKeyDirty = false;
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			value.RefreshHotKeyComponents();
		}
	}

	public void MarkRefreshHotKeyDirty()
	{
		RefreshHotKeyDirty = true;
	}

	private void RefreshHotKeyTextId()
	{
		if (!RefreshHotKeyTextIdDirty)
		{
			return;
		}
		RefreshHotKeyTextIdDirty = false;
		foreach (TsUiNavigationPanelConfig value in PanelConfigMap.Values)
		{
			value.RefreshHotKeyTextId();
		}
	}

	public void MarkRefreshHotKeyTextIdDirty()
	{
		RefreshHotKeyTextIdDirty = true;
	}

	internal void RefreshNavigation()
	{
		if (RefreshNavigationDirty)
		{
			RefreshNavigationDirty = false;
			if (UiNavigationViewManager.Instance.NeedSkipFindNavigationByCache() || SwitchNavigationFocusListener != null)
			{
				IsRefreshNavigationSwallowed = true;
				return;
			}
			ResetState();
			FindSuitableNavigation(isDefault: false);
		}
	}

	public void RestoreSwallowedRefreshNavigation()
	{
		if (IsRefreshNavigationSwallowed)
		{
			IsRefreshNavigationSwallowed = false;
			RefreshNavigationDirty = true;
		}
	}

	public void DiscardSwallowedRefreshNavigation()
	{
		IsRefreshNavigationSwallowed = false;
	}

	public void MarkRefreshNavigationDirty(int instanceId = 0)
	{
		RefreshListenerInstanceId = instanceId;
		RefreshNavigationDirty = true;
	}

	public void ResetNavigationDirty(int instanceId = 0)
	{
		if (RefreshListenerInstanceId == 0 || instanceId == 0 || RefreshListenerInstanceId == instanceId)
		{
			RefreshNavigationDirty = false;
		}
	}

	private void RefreshSwitchNavigationFocus()
	{
		if (SwitchNavigationFocusListener != null)
		{
			if (!((UnrealObject)SwitchNavigationFocusListener).IsValid())
			{
				SwitchNavigationFocusListener = null;
				RestoreSwallowedRefreshNavigation();
			}
			else
			{
				UiNavigationNewController.Instance.SwitchNavigationFocus(SwitchNavigationFocusListener);
				SwitchNavigationFocusListener = null;
				DiscardSwallowedRefreshNavigation();
			}
		}
	}

	public void MarkSwitchNavigationFocusDirty(TsUiNavigationBehaviorListener? listener)
	{
		SwitchNavigationFocusListener = listener;
	}

	private void InitGamepadControlMouse()
	{
		if (HasGamepadControlMouse())
		{
			GamepadControlInternal = new GamepadControlMouse(MainPanel.GamepadMouseItem, this);
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "UiNavigation:GamepadControlMouse 初始化手柄控制鼠标", new ReadOnlySpan<(string, object)>(("ViewName", (object)ViewName)));
		}
	}

	private void RefreshGamepadControl(float deltaTime)
	{
		GamepadControlInternal?.Tick(deltaTime);
	}

	public bool HasGamepadControlMouse()
	{
		return MainPanel?.IsGamepadControlMouse ?? false;
	}

	public void CanOverridePositionByGamepad(bool value)
	{
		GamepadControlInternal?.CanOverridePosition(value);
	}

	public void SetGamepadMouseMoveForward(float value)
	{
		GamepadControlInternal?.MoveForwardByGamepad(value);
	}

	public void SetGamepadMouseMoveRight(float value)
	{
		GamepadControlInternal?.MoveRightByGamepad(value);
	}

	public void SetGamepadMouseTrigger(bool isPress)
	{
		GamepadControlInternal?.TriggerByGamepad(isPress);
	}

	public void UpdateMousePositionByItem(UUIItem uiItem)
	{
		GamepadControlInternal?.UpdateMousePositionByItem(uiItem);
	}

	public void UpdateMousePositionForGuide(UUIItem uiItem)
	{
		GamepadControlInternal?.UpdateMousePositionForGuide(uiItem);
	}

	public void ResetNavigationFocusForGuide()
	{
		GamepadControlInternal?.ResetNavigationFocusForGuide();
	}

	public bool IsGamepadHitListenerUseDrag()
	{
		return GamepadControlInternal?.IsNearlyListenerUseDrag() ?? false;
	}

	public void SetLockUseDragState(bool value)
	{
		GamepadControlInternal?.SetLockUseDragState(value);
	}

	public TsUiNavigationBehaviorListener? GetHitComponentListener()
	{
		return GamepadControlInternal?.GetHitComponentListener();
	}

	public TsUiNavigationBehaviorListener? GetGuideUiListener()
	{
		return GamepadControlInternal?.GetGuideUiListener();
	}

	public TsUiNavigationBehaviorListener? GetAdsorbedListener()
	{
		return GamepadControlInternal?.GetAdsorbedListener();
	}

	public void NotifyNavigationMousePositionDragState(bool state)
	{
		GamepadControlInternal?.NotifyNavigationMousePositionDragState(state);
	}

	public Vector2D? GetMouseViewportPosition()
	{
		return GamepadControlInternal?.GetMouseViewportPosition();
	}

	public bool IsNavigationMousePositionDragging()
	{
		return GamepadControlInternal?.IsNavigationMousePositionDragging() ?? false;
	}

	public void SetDynamicScrollViewNavigationContext(NavigationDynamicScrollViewFindContext context)
	{
		if (DynamicScrollViewNavigationContext == null)
		{
			DynamicScrollViewNavigationContext = context;
		}
	}

	public void ClearDynamicScrollViewNavigationContext()
	{
		DynamicScrollViewNavigationContext = null;
	}

	public NavigationDynamicScrollViewFindContext? GetDynamicScrollViewNavigationContext()
	{
		return DynamicScrollViewNavigationContext;
	}

	public void TickViewHandle(float deltaTime)
	{
		RefreshNavigation();
		RefreshHotKeyComponents();
		RefreshHotKeyTextId();
		RefreshScrollData();
		RefreshSwitchNavigationFocus();
		RefreshGamepadControl(deltaTime);
	}
}
