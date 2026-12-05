using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class UiNavigationLogic : IStaticVariableResetter
{
	private static TInputHandle<InputDistributeDefine.EActionType> OnInputAction;

	private static TInputHandle<float> OnInputAxis;

	private static bool IsPress;

	static UiNavigationLogic()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void InitNavigationDelegate(ULGUIEventSystem eventSystem)
	{
		eventSystem.TryFindNavigationDelegate.Bind((Func<ELGUINavigationDirection, UUISelectableComponent, USceneComponent>)TryFindNavigationDelegate);
	}

	public static void ClearNavigationDelegate(ULGUIEventSystem eventSystem)
	{
		((FScriptDelegate)eventSystem.TryFindNavigationDelegate).Unbind();
	}

	public static USceneComponent? TryFindNavigationDelegate(ELGUINavigationDirection direction, UUISelectableComponent? selectable)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)direction == 0 && selectable == null)
		{
			ULGUIEventSystem? lguiEventSystem = LguiEventSystemManager.Instance.LguiEventSystem;
			if (lguiEventSystem == null)
			{
				return null;
			}
			return lguiEventSystem.navigationComponent;
		}
		if (UiNavigationGlobalData.IsBlockNavigation)
		{
			return null;
		}
		object sceneComponent;
		if (selectable == null)
		{
			ULGUIEventSystem? lguiEventSystem2 = LguiEventSystemManager.Instance.LguiEventSystem;
			sceneComponent = ((lguiEventSystem2 != null) ? lguiEventSystem2.navigationComponent : null);
		}
		else
		{
			sceneComponent = ((ULGUIBehaviour)selectable).GetRootComponent();
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = FindListener((USceneComponent?)sceneComponent);
		if (tsUiNavigationBehaviorListener == null)
		{
			return null;
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = FindNavigation(tsUiNavigationBehaviorListener, direction);
		TsUiNavigationPanelConfig? panelConfig = tsUiNavigationBehaviorListener.PanelConfig;
		if (panelConfig != null && panelConfig.CanOverrideFindNavigation(direction, tsUiNavigationBehaviorListener, tsUiNavigationBehaviorListener2))
		{
			return (tsUiNavigationBehaviorListener.PanelConfig?.HandleOverrideFindNavigation(direction, tsUiNavigationBehaviorListener, tsUiNavigationBehaviorListener2))?.GetSceneComponent();
		}
		HandleScrollViewLogic(tsUiNavigationBehaviorListener, tsUiNavigationBehaviorListener2, direction);
		HandleNavigateAudio(tsUiNavigationBehaviorListener2);
		return tsUiNavigationBehaviorListener2?.GetSceneComponent();
	}

	private static bool CheckIsUsefulDirection(UUIScrollViewWithScrollbarComponent scrollView, ELGUINavigationDirection direction)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if (((UUIScrollViewComponent)scrollView).Horizontal)
		{
			if ((int)direction != 2)
			{
				return (int)direction == 1;
			}
			return true;
		}
		if ((int)direction != 4)
		{
			return (int)direction == 3;
		}
		return true;
	}

	private static bool CheckNavigationConfig(bool isMoveRightOrDown, NavigationGroup? group)
	{
		if (group == null)
		{
			return false;
		}
		if (group.SlideToRightOrDown & isMoveRightOrDown)
		{
			return true;
		}
		if (group.SlideToLeftOrTop && !isMoveRightOrDown)
		{
			return true;
		}
		return false;
	}

	private static void HandleNormalScrollViewLogic(TsUiNavigationBehaviorListener originalListener, TsUiNavigationBehaviorListener? targetListener, ELGUINavigationDirection direction)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent val = originalListener.ScrollProxy?.ScrollView;
		NavigationGroup navigationGroup = originalListener.GetNavigationGroup();
		bool flag = (int)direction == 2 || (int)direction == 4;
		if (!CheckNavigationConfig(flag, navigationGroup) || !CheckIsUsefulDirection(val, direction))
		{
			return;
		}
		if (targetListener == null)
		{
			bool flag2 = !flag;
			if (val != null)
			{
				((UUIScrollViewComponent)val).SetScrollProgress((float)((!flag2) ? 1 : 0));
			}
			UiNavigationModel.Instance?.RepeatMove();
			UiNavigationViewManager.Instance.RefreshCurrentHotKey();
		}
		else if (!UiNavigationModeModule.FindOppositeNavigationResult.IsOppositeNavigationPositive)
		{
			if (val != null)
			{
				((UUIScrollViewComponent)val).SetScrollProgress((float)((!flag) ? 1 : 0));
			}
			UiNavigationModel.Instance?.RepeatMove();
			UiNavigationViewManager.Instance.RefreshCurrentHotKey();
		}
	}

	private static void HandleDynamicScrollViewLogic(TsUiNavigationBehaviorListener? originalListener, TsUiNavigationBehaviorListener targetListener, ELGUINavigationDirection direction)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		NavigationGroup navigationGroup = targetListener.GetNavigationGroup();
		UiNavigationScrollProxy? scrollProxy = targetListener.ScrollProxy;
		UINavigationWrapMode val;
		if (scrollProxy != null)
		{
			UUIScrollViewWithScrollbarComponent? scrollView = scrollProxy.ScrollView;
			if (((scrollView != null) ? new bool?(((UUIScrollViewComponent)scrollView).Horizontal) : ((bool?)null)) == true)
			{
				val = navigationGroup.HorizontalWrapMode;
				goto IL_004a;
			}
		}
		val = navigationGroup.VerticalWrapMode;
		goto IL_004a;
		IL_004a:
		UINavigationWrapMode val2 = val;
		UUIScrollViewWithScrollbarComponent? obj = targetListener.ScrollProxy?.ScrollView;
		UUIScrollViewWithScrollbarComponent? obj2 = ((obj is UUIDynScrollViewComponent) ? obj : null);
		bool flag = ((int)direction == 2 || (int)direction == 4) != UiNavigationModeModule.FindOppositeNavigationResult.IsOppositeNavigationPositive;
		((UUIDynScrollViewComponent)obj2).NavigateScrollToUIItem((targetListener != null) ? ((ULGUIBehaviour)targetListener).GetRootComponent() : null, flag, val2);
	}

	private static void HandleScrollViewLogic(TsUiNavigationBehaviorListener? originalListener, TsUiNavigationBehaviorListener? targetListener, ELGUINavigationDirection direction)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (originalListener != null && originalListener.HasNormalScrollView())
		{
			HandleNormalScrollViewLogic(originalListener, targetListener, direction);
		}
		if (targetListener != null && targetListener.HasDynamicScrollView())
		{
			HandleDynamicScrollViewLogic(originalListener, targetListener, direction);
		}
	}

	private static void HandleNavigateAudio(TsUiNavigationBehaviorListener? listener)
	{
		if (listener != null)
		{
			AudioSystem.Instance.PostEvent("play_ui_gamepad_navigation_common");
		}
	}

	private static TsUiNavigationBehaviorListener? FindNavigation(TsUiNavigationBehaviorListener listener, ELGUINavigationDirection direction)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		TsUiNavigationPanelConfig? panelConfig = listener.PanelConfig;
		if (panelConfig == null || !panelConfig.IsAllowNavigate())
		{
			return null;
		}
		if (!listener.GetNavigationComponent().CheckFindNavigationBefore())
		{
			return null;
		}
		USceneComponent val = null;
		NavigationGroup navigationGroup = listener.GetNavigationGroup();
		val = ((navigationGroup == null || navigationGroup.GroupType != 0) ? listener.FindNavigation(direction) : FindNormalNavigation(listener, direction, navigationGroup.AllowNavigationInSelfDynamic));
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = FindListener(val);
		if (!listener.GetNavigationComponent().CheckFindNavigationAfter(tsUiNavigationBehaviorListener))
		{
			return null;
		}
		return tsUiNavigationBehaviorListener;
	}

	private static USceneComponent? FindNormalNavigation(TsUiNavigationBehaviorListener listener, ELGUINavigationDirection direction, bool isAllowNavigationInSelfDynamic)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		USceneComponent val = listener.FindNavigation(direction);
		if (isAllowNavigationInSelfDynamic)
		{
			return val;
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = FindListener(val);
		if (tsUiNavigationBehaviorListener == null)
		{
			return val;
		}
		if (listener.ScrollViewActor == null && tsUiNavigationBehaviorListener.ScrollViewActor == null && listener.LayoutActor == null && tsUiNavigationBehaviorListener.LayoutActor == null)
		{
			return listener.GetSceneComponent();
		}
		if (listener.ScrollViewActor != tsUiNavigationBehaviorListener.ScrollViewActor)
		{
			return listener.GetSceneComponent();
		}
		if (listener.LayoutActor != tsUiNavigationBehaviorListener.LayoutActor)
		{
			return listener.GetSceneComponent();
		}
		return val;
	}

	private static TsUiNavigationBehaviorListener? FindListener(USceneComponent? sceneComponent)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (sceneComponent == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)sceneComponent).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null);
		}
		return obj as TsUiNavigationBehaviorListener;
	}

	public static TsUiNavigationPanelConfig? FindUiNavigationPanelConfig(AActor actor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AActor attachParentActor = actor.GetAttachParentActor();
		TsUiNavigationPanelConfig tsUiNavigationPanelConfig = null;
		while (attachParentActor != null)
		{
			tsUiNavigationPanelConfig = attachParentActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationPanelConfig.StaticClass())) as TsUiNavigationPanelConfig;
			if (tsUiNavigationPanelConfig != null)
			{
				break;
			}
			attachParentActor = attachParentActor.GetAttachParentActor();
		}
		return tsUiNavigationPanelConfig;
	}

	public static TsUiNavigationBehaviorListener FindUpNavigationListener(AActor actor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		AActor attachParentActor = actor.GetAttachParentActor();
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		while (attachParentActor != null && !(attachParentActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationPanelConfig.StaticClass())) is TsUiNavigationPanelConfig))
		{
			tsUiNavigationBehaviorListener = attachParentActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) as TsUiNavigationBehaviorListener;
			if (tsUiNavigationBehaviorListener != null)
			{
				break;
			}
			attachParentActor = attachParentActor.GetAttachParentActor();
		}
		return tsUiNavigationBehaviorListener;
	}

	public static void BindHotKeyComponentAction(HotKeyComponent hotKeyComponent, bool bAdd)
	{
		UiNavigationModel instance = UiNavigationModel.Instance;
		string actionName = hotKeyComponent.GetActionName();
		if (string.IsNullOrEmpty(actionName))
		{
			return;
		}
		HashSet<HotKeyComponent> orAddActionHotKeyComponentSet = instance.GetOrAddActionHotKeyComponentSet(actionName);
		if (bAdd)
		{
			if (orAddActionHotKeyComponentSet.Count <= 0)
			{
				InputDistributeController.Instance.BindAction(actionName, OnInputAction);
			}
			if (!orAddActionHotKeyComponentSet.Contains(hotKeyComponent))
			{
				orAddActionHotKeyComponentSet.Add(hotKeyComponent);
			}
		}
		else if (orAddActionHotKeyComponentSet.Count > 0)
		{
			orAddActionHotKeyComponentSet.Remove(hotKeyComponent);
			if (orAddActionHotKeyComponentSet.Count <= 0)
			{
				InputDistributeController.Instance.UnBindAction(actionName, OnInputAction);
			}
		}
	}

	public static void BindHotKeyComponentAxis(HotKeyComponent hotKeyComponent, bool bAdd)
	{
		UiNavigationModel instance = UiNavigationModel.Instance;
		string axisName = hotKeyComponent.GetAxisName();
		if (string.IsNullOrEmpty(axisName))
		{
			return;
		}
		HashSet<HotKeyComponent> orAddAxisHotKeyComponentsSet = instance.GetOrAddAxisHotKeyComponentsSet(axisName);
		if (bAdd)
		{
			if (orAddAxisHotKeyComponentsSet.Count <= 0)
			{
				InputDistributeController.Instance.BindAxis(axisName, OnInputAxis);
			}
			if (!orAddAxisHotKeyComponentsSet.Contains(hotKeyComponent))
			{
				orAddAxisHotKeyComponentsSet.Add(hotKeyComponent);
			}
		}
		else if (orAddAxisHotKeyComponentsSet.Count != 0)
		{
			orAddAxisHotKeyComponentsSet.Remove(hotKeyComponent);
			if (orAddAxisHotKeyComponentsSet.Count == 0)
			{
				InputDistributeController.Instance.UnBindAxis(axisName, OnInputAxis);
			}
		}
	}

	public static bool HasActiveListenerInGroup(NavigationGroup? groupConfig)
	{
		if (groupConfig == null)
		{
			return false;
		}
		int i = 0;
		for (int count = groupConfig.ListenerList.Count; i < count; i++)
		{
			if (groupConfig.ListenerList[i].IsListenerActive())
			{
				return true;
			}
		}
		return false;
	}

	public static void UpdateNavigationListener(TsUiNavigationBehaviorListener? listener)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		UiNavigationModel instance = UiNavigationModel.Instance;
		if (instance != null)
		{
			ULGUIEventSystem? lguiEventSystem = LguiEventSystemManager.Instance.LguiEventSystem;
			Nullable val = ((listener != null) ? new Nullable(((ULGUIBehaviour)listener).RootUIComp) : ((Nullable)null));
			lguiEventSystem.navigationComponent = (USceneComponent)(object)(val.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault()) : null);
			instance.SetCursorFollowItem(listener);
			MemoryGroupConfigLastSelect(listener);
			EventSystem.Instance.Emit(EEventName.UpdateNavigationListener);
		}
	}

	public static void UpdateSameNavigationListener(TsUiNavigationBehaviorListener listener)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if ((object)LguiEventSystemManager.Instance.LguiEventSystem.navigationComponent == ((ULGUIBehaviour)listener).RootUIComp.Get())
		{
			UiNavigationModel instance = UiNavigationModel.Instance;
			if (instance != null)
			{
				instance.SetCursorFollowItem(listener);
				MemoryGroupConfigLastSelect(listener);
				EventSystem.Instance.Emit(EEventName.UpdateNavigationListener);
			}
		}
	}

	public static void MemoryGroupConfigLastSelect(TsUiNavigationBehaviorListener? listener)
	{
		if (listener != null)
		{
			NavigationGroup navigationGroup = listener.GetNavigationGroup();
			if (navigationGroup == null)
			{
				Log.Instance.Error((ELogModule)149, (ELogAuthor)10, "[MemoryGroupConfigLastSelect]查找不到当前导航的导航组,逻辑上有问题", default(ReadOnlySpan<(string, object)>));
			}
			else if (navigationGroup.SelectableMemory)
			{
				navigationGroup.LastSelectListener = listener;
			}
		}
	}

	public static void HandleInputControllerTypeChange()
	{
		bool flag = Info.Instance.IsInGamepad();
		TsLguiEventSystemActor lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
		if (lguiEventSystemActor == null)
		{
			UiNavigationModel.Instance.SetIsUseMouse(!flag);
			return;
		}
		if (lguiEventSystemActor.GetPointerEventData(0f) == null)
		{
			UiNavigationModel.Instance.SetIsUseMouse(!flag);
			return;
		}
		bool flag2 = UiNavigationViewManager.Instance.GetCurrentViewHandle()?.GetCurrentPanel().AllowNavigateInKeyBoard ?? true;
		if (flag)
		{
			lguiEventSystemActor.SetIsUseMouse(value: false);
			lguiEventSystemActor.SwitchToNavigationInputType();
			lguiEventSystemActor.UpdateNavigationListener(null);
			UiNavigationModel.Instance.SetIsUseMouse(value: false);
			if (!flag2)
			{
				EventSystem.Instance.Emit(EEventName.ResetNavigationListener);
			}
		}
		else if (!flag2)
		{
			UiNavigationModel.Instance.SetIsUseMouse(value: true);
			EventSystem.Instance.Emit(EEventName.ResetNavigationListener);
		}
		else
		{
			UiNavigationModel.Instance.SetIsUseMouse(!flag);
		}
	}

	public static void ForceChangeInputType()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		if (!Info.Instance.IsInKeyBoard())
		{
			return;
		}
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if (currentViewHandle != null && !currentViewHandle.GetCurrentPanel().IsAllowNavigate())
		{
			TsLguiEventSystemActor lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
			if (lguiEventSystemActor != null && (int)lguiEventSystemActor.GetPointerEventData(0f).inputType == 1)
			{
				lguiEventSystemActor.SetIsForceChange(value: true);
			}
		}
	}

	public static void ExecuteInputNavigation(string actionName, InputDistributeDefine.EActionType actionType)
	{
		if (actionType == InputDistributeDefine.EActionType.Release)
		{
			if (IsPress)
			{
				IsPress = false;
				LguiEventSystemManager.Instance.InputNavigation(actionName, InputDistributeDefine.EActionType.Release);
			}
			return;
		}
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if (currentViewHandle != null && currentViewHandle.GetFocusListener() != null)
		{
			IsPress = true;
			LguiEventSystemManager.Instance.InputNavigation(actionName, InputDistributeDefine.EActionType.Press);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		OnInputAction = (string actionName, InputDistributeDefine.EActionType actionType, InputIdentification _) =>
		{
			UiNavigationModel instance = UiNavigationModel.Instance;
			if (instance == null)
			{
				return;
			}
			foreach (HotKeyComponent item in new HashSet<HotKeyComponent>(instance.GetActionHotKeyComponentSet(actionName)))
			{
				if (item.IsHotKeyActive())
				{
					if (actionType == InputDistributeDefine.EActionType.Press)
					{
						item.Press();
					}
					else
					{
						item.Release();
					}
				}
			}
		};
		OnInputAxis = (string axisName, float value, InputIdentification _) =>
		{
			UiNavigationModel instance = UiNavigationModel.Instance;
			if (instance == null)
			{
				return;
			}
			foreach (HotKeyComponent item2 in new HashSet<HotKeyComponent>(instance.GetAxisHotKeyComponentSet(axisName)))
			{
				if (item2.IsAllowTickContinue())
				{
					item2.InputAxis(axisName, value);
				}
			}
		};
		IsPress = false;
	}

	public static void ResetStaticDefaultValue()
	{
		OnInputAction = null;
		OnInputAxis = null;
		IsPress = false;
	}
}
