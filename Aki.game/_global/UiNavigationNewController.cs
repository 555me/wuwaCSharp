using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using UnrealEngine;

[TickController(0)]
public class UiNavigationNewController : UiControllerBase
{
	protected Vector2D DefaultPivot = Vector2D.Create(0.5, 0.5);

	private UiNavigationViewHandle? GuideNavigationViewHandle;

	private static UiNavigationNewController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static UiNavigationNewController Instance => _Instance;

	private NavigationScrollbarData? GetCurrentNavigationScrollbarData()
	{
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if (currentViewHandle == null)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[GetCurrentNavigationScrollbarData]查找不到当前的导航句柄", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return currentViewHandle.GetScrollbarData();
	}

	public TsUiNavigationBehaviorListener? GetCurrentNavigationActiveListenerByTag(string tag, bool isAllowEmpty = false)
	{
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if (currentViewHandle == null)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[GetCurrentNavigationActiveListenerByTag]查找不到当前的导航句柄", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (!currentViewHandle.GetIsActive())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Tag", tag);
			buffer[1] = ("ViewName", currentViewHandle.ViewName);
			instance.Info((ELogModule)152, (ELogAuthor)10, "[GetCurrentNavigationActiveListenerByTag]当前的导航句柄不在显示中", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		TsUiNavigationBehaviorListener activeListenerByTag = currentViewHandle.GetActiveListenerByTag(tag);
		if (activeListenerByTag == null && !isAllowEmpty)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Tag", tag);
			buffer2[1] = ("ViewName", currentViewHandle.ViewName);
			instance2.Error((ELogModule)152, (ELogAuthor)10, "[GetCurrentNavigationActiveListenerByTag]查找不到对应的按钮", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		return activeListenerByTag;
	}

	public TsUiNavigationBehaviorListener? GetCurrentNavigationFocusListener()
	{
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if (currentViewHandle == null)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[GetCurrentNavigationFocusListener]查找不到当前的导航句柄", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		TsUiNavigationBehaviorListener focusListener = currentViewHandle.GetFocusListener();
		if (focusListener == null)
		{
			return null;
		}
		return focusListener;
	}

	private NavigationGroup? GetCurrentNavigationListenerGroup()
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener == null)
		{
			return null;
		}
		UiNavigationLogic.MemoryGroupConfigLastSelect(currentNavigationFocusListener);
		NavigationGroup navigationGroup = currentNavigationFocusListener.GetNavigationGroup();
		if (navigationGroup == null)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "[GetCurrentNavigationListenerGroup]查找不到当前导航的导航组,逻辑上有问题", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return navigationGroup;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.LoadLguiEventSystemActor, (Action)Initialize);
		EventSystem.Instance.Add(EEventName.DestroyLguiEventSystemActor, (Action)Destroy);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, InputControllerMainTypeChange);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		EventSystem.Instance.Add(EEventName.PointerInputTypeChange, (Delegate)new Action<ELGUIPointerInputType>(PointerInputTypeChange));
		int num = 4;
		List<string> list = new List<string>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<string> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = "UI方向上";
		num2++;
		span[num2] = "UI方向下";
		num2++;
		span[num2] = "UI方向左";
		num2++;
		span[num2] = "UI方向右";
		List<string> actionNames = list;
		InputDistributeController.Instance.BindActions(actionNames, OnInputNavigation);
		InputDistributeController.Instance.BindAction("手柄引导下一步", OnGuideInputNavigation);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.LoadLguiEventSystemActor, (Action)Initialize);
		EventSystem.Instance.Remove(EEventName.DestroyLguiEventSystemActor, (Action)Destroy);
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(InputControllerMainTypeChange));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		EventSystem.Instance.Remove(EEventName.PointerInputTypeChange, (Delegate)new Action<ELGUIPointerInputType>(PointerInputTypeChange));
		int num = 4;
		List<string> list = new List<string>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<string> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = "UI方向上";
		num2++;
		span[num2] = "UI方向下";
		num2++;
		span[num2] = "UI方向左";
		num2++;
		span[num2] = "UI方向右";
		List<string> actionNames = list;
		InputDistributeController.Instance.UnBindActions(actionNames, OnInputNavigation);
		InputDistributeController.Instance.UnBindAction("手柄引导下一步", OnGuideInputNavigation);
	}

	private void Initialize()
	{
		ULGUIEventSystem lguiEventSystem = LguiEventSystemManager.Instance.LguiEventSystem;
		if (lguiEventSystem != null)
		{
			UiNavigationLogic.InitNavigationDelegate(LguiEventSystemManager.Instance.LguiEventSystem);
			lguiEventSystem.HighlightWhenMouseMoveOut = UiNavigationConfig.Instance.GetHighlightWhenMouseMoveOut();
			UUISelectableComponent.SetShieldMobileHighlight(UiNavigationConfig.Instance.GetMobileHighlight());
			UUISelectableComponent.SetShieldPCPress(UiNavigationConfig.Instance.GetPcPress());
			InputDistributeModel.Instance.AddInputDistributeTagChangedListener("UiInputRoot.Navigation", OnNavigationTagChanged);
		}
	}

	private void Destroy()
	{
		UiNavigationLogic.ClearNavigationDelegate(LguiEventSystemManager.Instance.LguiEventSystem);
		InputDistributeModel.Instance?.RemoveInputDistributeTagChangedListener("UiInputRoot.Navigation", OnNavigationTagChanged);
	}

	private void OnNavigationTagChanged(string tagName, bool tagExist)
	{
		if (!tagExist)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "导航的输入分发被删除,需要抬起持续输入的按钮", default(ReadOnlySpan<(string, object)>));
			UiNavigationJoystickInput.ResetJoystickActionInput();
		}
	}

	private void InputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)last == 2 || (int)last == 1)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "输入总类型发生变更,需要抬起持续输入的按钮", default(ReadOnlySpan<(string, object)>));
			UiNavigationJoystickInput.ResetJoystickActionInput();
		}
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("last", last);
		buffer[1] = ("now", now);
		instance.Info((ELogModule)152, (ELogAuthor)10, "[InputChange]输入类型改变!", (ReadOnlySpan<(string, object)>)buffer);
		UiNavigationModel.Instance.InputControllerModeChange();
		UiNavigationLogic.HandleInputControllerTypeChange();
		UiNavigationLogic.ForceChangeInputType();
		UiNavigationViewManager.Instance.RefreshCurrentHotKey();
	}

	private void PointerInputTypeChange(ELGUIPointerInputType type)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInGamepad())
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[InputChange]输入类型改变!", new ReadOnlySpan<(string, object)>(("InputType", (object)type)));
			UiNavigationLogic.HandleInputControllerTypeChange();
		}
	}

	private void OnInputNavigation(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		UiNavigationJoystickInput.TriggerActionInputTick(actionName, actionType);
	}

	private void OnGuideInputNavigation(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		UiNavigationModel instance = UiNavigationModel.Instance;
		if (instance != null && instance.GuideFocusListener != null)
		{
			ClickButtonInternal(instance.GuideFocusListener);
			ResetNavigationFocusForGuide();
		}
	}

	protected override void OnTick(float delta)
	{
		UiNavigationJoystickInput.Tick(delta);
		UiNavigationModel.Instance.Tick(delta);
	}

	public void HotKeyCloseView()
	{
		TsUiNavigationBehaviorListener currentNavigationActiveListenerByTag = GetCurrentNavigationActiveListenerByTag("tag1", isAllowEmpty: true);
		if (Info.Instance.IsInGamepad() && JumpNavigationGroup((ELGUINavigationDirection)6))
		{
			(currentNavigationActiveListenerByTag?.GetNavigationComponent() as INavigationInteractPrevGroup)?.InteractClickPrevGroup();
		}
		else if (currentNavigationActiveListenerByTag != null)
		{
			ClickButtonInternal(currentNavigationActiveListenerByTag);
		}
	}

	public void ClickButton(string tag)
	{
		TsUiNavigationBehaviorListener currentNavigationActiveListenerByTag = GetCurrentNavigationActiveListenerByTag(tag, isAllowEmpty: true);
		if (currentNavigationActiveListenerByTag != null)
		{
			ClickButtonInternal(currentNavigationActiveListenerByTag);
		}
	}

	public bool SimulateClickItem(UUIItem uiItem, Nullable pivot)
	{
		TsLguiEventSystemActor lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
		if (lguiEventSystemActor == null)
		{
			return false;
		}
		int pointerId = UiNavigationInputEventData.ActivateInputEventDataOnce();
		return lguiEventSystemActor.SimulateClickButton(pointerId, uiItem, pivot);
	}

	private void ClickButtonInternal(TsUiNavigationBehaviorListener listener)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!InMaskState())
		{
			if (SimulateClickItem(TWeakObjectPtr<UUIItem>.op_Implicit(listener.GetBehaviorComponent().RootUIComp), listener.ClickPivot))
			{
				(listener.GetNavigationComponent() as INavigationInteractClick)?.InteractClickHandle();
				UiNavigationModel.Instance?.RepeatMove();
			}
			else
			{
				(listener.GetNavigationComponent() as INavigationInteractFailClick)?.InteractClickFailHandle();
			}
		}
	}

	public void ClickButtonInside(string tag)
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = GetFocusListenerInsideListenerByTag(currentNavigationFocusListener, tag);
			if (tsUiNavigationBehaviorListener == null)
			{
				tsUiNavigationBehaviorListener = currentNavigationFocusListener.GetChildListenerByTag(tag);
			}
			if (tsUiNavigationBehaviorListener == null)
			{
				Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "[ClickButtonInside]查找不到对应的热键按钮", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
			}
			else
			{
				ClickButtonInternal(tsUiNavigationBehaviorListener);
			}
		}
	}

	public bool Interact(bool bPress, int configId)
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener == null)
		{
			return false;
		}
		if (bPress)
		{
			return PointDownUpInternal(currentNavigationFocusListener, isPress: true, configId, DefaultPivot);
		}
		return PointDownUpInternal(currentNavigationFocusListener, isPress: false, configId, DefaultPivot);
	}

	public bool InteractRelease(int configId, TsUiNavigationBehaviorListener? listener)
	{
		if (listener == null)
		{
			return false;
		}
		return PointDownUpInternal(listener, isPress: false, configId, DefaultPivot);
	}

	public void InteractClick()
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		InteractClickByListener(currentNavigationFocusListener);
	}

	public void InteractClickByListener(TsUiNavigationBehaviorListener? listener)
	{
		if (listener != null)
		{
			UiNavigationGlobalData.IsAllowLoopScrollInteractHighlight = true;
			ClickButtonInternal(listener);
			UiNavigationGlobalData.IsAllowLoopScrollInteractHighlight = false;
		}
	}

	public void FindScrollbar(bool isNext)
	{
		NavigationScrollbarData currentNavigationScrollbarData = GetCurrentNavigationScrollbarData();
		if (currentNavigationScrollbarData != null)
		{
			if (isNext)
			{
				currentNavigationScrollbarData.FindNextScrollbar();
			}
			else
			{
				currentNavigationScrollbarData.FindPrevScrollbar();
			}
		}
	}

	public void ScrollBarChangeSchedule(float value)
	{
		NavigationScrollbarData currentNavigationScrollbarData = GetCurrentNavigationScrollbarData();
		if (currentNavigationScrollbarData != null)
		{
			UUIScrollViewComponent currentScrollbar = currentNavigationScrollbarData.GetCurrentScrollbar();
			HandleScrollbarComponentSetValue((ULGUIBehaviour)(object)currentScrollbar, value);
		}
	}

	public void ScrollBarChangeScheduleByListener(TsUiNavigationBehaviorListener listener, float value)
	{
		ULGUIBehaviour behaviorComponent = listener.GetBehaviorComponent();
		UUIScrollViewComponent val = (UUIScrollViewComponent)(object)((behaviorComponent is UUIScrollViewComponent) ? behaviorComponent : null);
		if (val != null)
		{
			HandleScrollbarComponentSetValue((ULGUIBehaviour)(object)val, value);
		}
	}

	public void VerticalScrollBarChangeSchedule(float value)
	{
		NavigationScrollbarData currentNavigationScrollbarData = GetCurrentNavigationScrollbarData();
		if (currentNavigationScrollbarData != null)
		{
			UUIScrollViewComponent currentScrollbar = currentNavigationScrollbarData.GetCurrentScrollbar();
			if (currentScrollbar != null)
			{
				HandleVerticalScrollbarComponentSetValue((ULGUIBehaviour)(object)currentScrollbar, value);
			}
		}
	}

	public void HorizontalScrollBarChangeSchedule(float value)
	{
		NavigationScrollbarData currentNavigationScrollbarData = GetCurrentNavigationScrollbarData();
		if (currentNavigationScrollbarData != null)
		{
			UUIScrollViewComponent currentScrollbar = currentNavigationScrollbarData.GetCurrentScrollbar();
			HandleHorizontalScrollbarComponentSetValue((ULGUIBehaviour)(object)currentScrollbar, value);
		}
	}

	public void BookMarkNavigation(ELGUINavigationDirection direction, string tag)
	{
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Expected I4, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Invalid comparison between Unknown and I4
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Invalid comparison between Unknown and I4
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Invalid comparison between Unknown and I4
		TsUiNavigationBehaviorListener currentNavigationActiveListenerByTag = GetCurrentNavigationActiveListenerByTag(tag);
		if (currentNavigationActiveListenerByTag == null)
		{
			return;
		}
		NavigationGroup navigationGroup = currentNavigationActiveListenerByTag.GetNavigationGroup();
		if (navigationGroup == null)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "[BookMarkNavigation]查找不到对应的导航组", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
			return;
		}
		UUIExtendToggle val = null;
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			if (listener.IsCanFocus())
			{
				list.Add(listener);
			}
		}
		List<TsUiNavigationBehaviorListener> list2 = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationBehaviorListener item in list)
		{
			if (item.IsSelectedToggle())
			{
				list2.Add(item);
			}
		}
		if (list2.Count == 1)
		{
			UUISelectableComponent? selectableComponent = list2[0].GetSelectableComponent();
			val = (UUIExtendToggle)(object)((selectableComponent is UUIExtendToggle) ? selectableComponent : null);
		}
		else if (list2.Count > 1)
		{
			List<int> list3 = new List<int>();
			foreach (TsUiNavigationBehaviorListener item2 in list2)
			{
				list3.Add(list.IndexOf(item2));
			}
			list3.Sort();
			bool flag = true;
			for (int i = 1; i < list3.Count; i++)
			{
				if (list3[i] != list3[i - 1] + 1)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				UUISelectableComponent? selectableComponent2 = list[list3[list3.Count - 1]].GetSelectableComponent();
				val = (UUIExtendToggle)(object)((selectableComponent2 is UUIExtendToggle) ? selectableComponent2 : null);
			}
			else
			{
				int num;
				if ((int)direction != 2 && (int)direction != 4 && (int)direction != 5)
				{
					num = list3[0];
				}
				else
				{
					num = list3[list3.Count - 1];
				}
				int index = num;
				UUISelectableComponent? selectableComponent3 = list[index].GetSelectableComponent();
				val = (UUIExtendToggle)(object)((selectableComponent3 is UUIExtendToggle) ? selectableComponent3 : null);
			}
		}
		USceneComponent? val2 = UiNavigationLogic.TryFindNavigationDelegate(direction, (UUISelectableComponent?)(object)val);
		object obj;
		if (val2 == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)val2).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass())) : null);
		}
		UUIExtendToggle val3 = (UUIExtendToggle)((obj is UUIExtendToggle) ? obj : null);
		if (val3 == null || val == val3)
		{
			Nullable val4 = null;
			USceneComponent? val5 = UiNavigationLogic.TryFindNavigationDelegate(((direction - 1) switch
			{
				2 => (Nullable)(ELGUINavigationDirection)1, 
				3 => (ELGUINavigationDirection)2, 
				0 => (ELGUINavigationDirection)3, 
				1 => (ELGUINavigationDirection)4, 
				_ => (ELGUINavigationDirection)0, 
			}).Value, (UUISelectableComponent?)(object)val);
			object obj2;
			if (val5 == null)
			{
				obj2 = null;
			}
			else
			{
				AActor owner2 = ((UActorComponent)val5).GetOwner();
				obj2 = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass())) : null);
			}
			val3 = (UUIExtendToggle)((obj2 is UUIExtendToggle) ? obj2 : null);
		}
		if (val3 == null)
		{
			return;
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = ((UActorComponent)val3).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) as TsUiNavigationBehaviorListener;
		if (((UUISelectableComponent)val3).bAutoScrollOnSelected && tsUiNavigationBehaviorListener != null)
		{
			UiNavigationScrollProxy? scrollProxy = tsUiNavigationBehaviorListener.ScrollProxy;
			bool? flag2;
			if (scrollProxy == null)
			{
				flag2 = null;
			}
			else
			{
				UUIScrollViewWithScrollbarComponent? scrollView = scrollProxy.ScrollView;
				flag2 = ((scrollView != null) ? new bool?(((UnrealObject)scrollView).IsValid()) : ((bool?)null));
			}
			bool? flag3 = flag2;
			if (flag3 == true)
			{
				NavigateScrollTo(tsUiNavigationBehaviorListener);
			}
		}
		ClickButtonInternal(tsUiNavigationBehaviorListener);
		if (navigationGroup.RefreshNavigation)
		{
			MarkViewHandleRefreshNavigationDirty();
		}
	}

	public void MarkViewHandleRefreshNavigationDirty()
	{
		UiNavigationViewManager.Instance.GetCurrentViewHandle()?.MarkRefreshNavigationDirty();
	}

	public void MarkViewHandleRefreshNavigationDirtyByGroupItem(UUIItem uiItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (((UActorComponent)uiItem).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationPanelConfig.StaticClass())) is TsUiNavigationPanelConfig { ViewHandle: { } viewHandle })
		{
			viewHandle.MarkRefreshNavigationDirty();
		}
	}

	public bool JumpNavigationGroupByTag(string tag)
	{
		NavigationGroup currentNavigationListenerGroup = GetCurrentNavigationListenerGroup();
		if (currentNavigationListenerGroup == null)
		{
			return false;
		}
		if (StringUtils.IsBlank(tag))
		{
			return JumpNavigationGroup((ELGUINavigationDirection)5);
		}
		string text = default;
		string nextGroupName = (currentNavigationListenerGroup.GroupNameMap.TryGetValue(tag, ref text) ? text : string.Empty);
		return JumpNavigationGroupByName(currentNavigationListenerGroup.GroupName, nextGroupName);
	}

	public bool JumpNavigationGroupByName(string lastGroupName, string nextGroupName)
	{
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		bool flag = ChangeFocusListenerByGroupName(currentViewHandle, nextGroupName);
		if (flag)
		{
			NavigationGroup activeNavigationGroupByNameCheckAll = currentViewHandle.GetActiveNavigationGroupByNameCheckAll(nextGroupName);
			if (activeNavigationGroupByNameCheckAll != null)
			{
				activeNavigationGroupByNameCheckAll.PrevGroupName = lastGroupName;
			}
		}
		return flag;
	}

	public bool JumpNavigationGroup(ELGUINavigationDirection direction)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		NavigationGroup currentNavigationListenerGroup = GetCurrentNavigationListenerGroup();
		if (currentNavigationListenerGroup == null)
		{
			return false;
		}
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if ((int)direction != 5)
		{
			if ((int)direction == 6)
			{
				bool flag = ChangeFocusListenerByGroupName(currentViewHandle, currentNavigationListenerGroup.PrevGroupName);
				if (flag && currentNavigationListenerGroup.SelectableMemory)
				{
					currentNavigationListenerGroup.LastSelectListener = null;
				}
				return flag;
			}
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "导航组跳转方向错误", new ReadOnlySpan<(string, object)>(("direction", (object)direction)));
			return false;
		}
		return ChangeFocusListenerByGroupName(currentViewHandle, currentNavigationListenerGroup.NextGroupName);
	}

	private bool ChangeFocusListenerByGroupName(UiNavigationViewHandle viewHandle, string groupName)
	{
		if (UiNavigationGlobalData.IsBlockNavigation)
		{
			return false;
		}
		NavigationGroup activeNavigationGroupByNameCheckAll = viewHandle.GetActiveNavigationGroupByNameCheckAll(groupName);
		if (activeNavigationGroupByNameCheckAll == null)
		{
			return false;
		}
		TsUiNavigationBehaviorListener canNavigationListenerInGroup = GetCanNavigationListenerInGroup(activeNavigationGroupByNameCheckAll);
		if (canNavigationListenerInGroup == null)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[ChangeFocusListenerByGroupName]找不到可跳转的导航对象", new ReadOnlySpan<(string, object)>(("GroupName", (object)groupName)));
			return false;
		}
		NavigateScrollTo(canNavigationListenerInGroup);
		SwitchNavigationFocus(canNavigationListenerInGroup);
		return true;
	}

	private void NavigateScrollTo(TsUiNavigationBehaviorListener listener)
	{
		if (listener.ScrollProxy?.ScrollView != null)
		{
			UUISelectableComponent selectableComponent = listener.GetSelectableComponent();
			if (selectableComponent != null)
			{
				listener.ScrollProxy.ScrollView.ScrollTo(((ULGUIBehaviour)selectableComponent).GetRootComponent(), false);
			}
		}
	}

	private TsUiNavigationBehaviorListener? GetCanNavigationListenerInGroup(NavigationGroup groupConfig)
	{
		if (groupConfig == null)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[GetActiveListenerInGroup]找不到导航组", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (groupConfig.SelectableMemory && groupConfig.LastSelectListener != null)
		{
			TsUiNavigationBehaviorListener lastSelectListener = groupConfig.LastSelectListener;
			if (lastSelectListener.IsCanFocus())
			{
				return lastSelectListener;
			}
		}
		return FindListenerByGroupConfig(groupConfig);
	}

	private static TsUiNavigationBehaviorListener? GetLastCanNavigationListenerInGroup(NavigationGroup? groupConfig)
	{
		if (groupConfig == null)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[GetLastCanNavigationListenerInGroup]找不到导航组", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		List<TsUiNavigationBehaviorListener> listenerList = groupConfig.ListenerList;
		if (listenerList.Count <= 0)
		{
			return null;
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>(listenerList);
		list.Sort((TsUiNavigationBehaviorListener a, TsUiNavigationBehaviorListener b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			return ((ULGUIBehaviour)b).RootUIComp.Get().GetFlattenHierarchyIndex().CompareTo(((ULGUIBehaviour)a).RootUIComp.Get().GetFlattenHierarchyIndex());
		});
		for (int num = 0; num < list.Count; num++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = list[num];
			if (tsUiNavigationBehaviorListener.IsCanFocus())
			{
				Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[GetLastCanNavigationListenerInGroup]找到最后一个可导航对象", new ReadOnlySpan<(string, object)>(("i", (object)num)));
				return tsUiNavigationBehaviorListener;
			}
		}
		return null;
	}

	private TsUiNavigationBehaviorListener? FindListenerByGroupConfig(NavigationGroup groupConfig)
	{
		if (groupConfig.DefaultListener != null)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = groupConfig.DefaultListener;
			if (tsUiNavigationBehaviorListener.IsIgnoreScrollOrLayoutCheckInSwitchGroup())
			{
				return FindLoopOrLayoutListener(groupConfig);
			}
			if (tsUiNavigationBehaviorListener.GetNavigationGroup() != null && tsUiNavigationBehaviorListener.GetNavigationGroup().SuitableListenerByNoDynamic)
			{
				TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = FindSuitableListenerWithoutLayout(groupConfig);
				if (tsUiNavigationBehaviorListener2 != null)
				{
					tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
				}
			}
			if (!tsUiNavigationBehaviorListener.IsScrollOrLayoutActor() && tsUiNavigationBehaviorListener.IsCanFocus())
			{
				return tsUiNavigationBehaviorListener;
			}
		}
		return FindLoopOrDynListener(groupConfig);
	}

	public TsUiNavigationBehaviorListener? FindLoopOrDynListener(NavigationGroup groupConfig)
	{
		TsUiNavigationBehaviorListener defaultListener = groupConfig.DefaultListener;
		if (defaultListener != null)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = FindLoopOrLayoutListenerWithDefault(groupConfig, defaultListener);
			if (tsUiNavigationBehaviorListener != null)
			{
				return tsUiNavigationBehaviorListener;
			}
		}
		return FindLoopOrLayoutListener(groupConfig);
	}

	private TsUiNavigationBehaviorListener? FindDynListenerWithoutDefault(NavigationGroup groupConfig, TsUiNavigationBehaviorListener defaultListener)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		UUIScrollViewWithScrollbarComponent? obj = defaultListener.ScrollProxy?.ScrollView;
		UUIDynScrollViewComponent val = (UUIDynScrollViewComponent)(object)((obj is UUIDynScrollViewComponent) ? obj : null);
		TArray<TWeakObjectPtr<AUIBaseActor>> displayItemArray = val.DisplayItemArray;
		int i = 0;
		for (int num = displayItemArray.Num(); i < num; i++)
		{
			TWeakObjectPtr<AUIBaseActor> val2 = displayItemArray.Get(i);
			List<TsUiNavigationBehaviorListener> dynListenerListInGroup = GetDynListenerListInGroup(TWeakObjectPtr<AUIBaseActor>.op_Implicit(val2), groupConfig, val);
			if (dynListenerListInGroup.Count == 0)
			{
				continue;
			}
			int j = 0;
			for (int count = dynListenerListInGroup.Count; j < count; j++)
			{
				TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = dynListenerListInGroup[j];
				if (tsUiNavigationBehaviorListener == null && tsUiNavigationBehaviorListener2.IsCanFocus())
				{
					tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
				}
				if (tsUiNavigationBehaviorListener2.IsInDynScrollDisplay() && tsUiNavigationBehaviorListener2.IsInScrollOrLayoutCanFocus())
				{
					return tsUiNavigationBehaviorListener2;
				}
			}
		}
		return tsUiNavigationBehaviorListener;
	}

	private TsUiNavigationBehaviorListener? FindMultiTemplateScrollListenerWithoutDefault(NavigationGroup groupConfig, TsUiNavigationBehaviorListener defaultListener)
	{
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		AActor scrollOrLayoutActor = defaultListener.GetScrollOrLayoutActor();
		List<TsUiNavigationBehaviorListener> multiTemplateScrollSortListenerList = groupConfig.MultiTemplateScrollSortListenerList;
		int i = 0;
		for (int count = multiTemplateScrollSortListenerList.Count; i < count; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = multiTemplateScrollSortListenerList[i];
			if (tsUiNavigationBehaviorListener == null && tsUiNavigationBehaviorListener2.IsCanFocus())
			{
				tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
			}
			if (tsUiNavigationBehaviorListener2.IsInScrollDisplayByGridActor() && (scrollOrLayoutActor == null || tsUiNavigationBehaviorListener2.GetScrollOrLayoutActor() == scrollOrLayoutActor) && tsUiNavigationBehaviorListener2.IsInScrollOrLayoutCanFocus())
			{
				return tsUiNavigationBehaviorListener2;
			}
		}
		return tsUiNavigationBehaviorListener;
	}

	private TsUiNavigationBehaviorListener? FindLoopOrLayoutListenerWithoutDefault(NavigationGroup groupConfig, TsUiNavigationBehaviorListener listener)
	{
		if (listener.HasDynamicScrollView())
		{
			return FindDynListenerWithoutDefault(groupConfig, listener);
		}
		if (listener.HasMultiTemplateScrollView())
		{
			return FindMultiTemplateScrollListenerWithoutDefault(groupConfig, listener);
		}
		if (listener.IsInScrollOrLayoutCanFocus())
		{
			return listener;
		}
		return null;
	}

	private TsUiNavigationBehaviorListener? FindLoopOrLayoutListener(NavigationGroup groupConfig)
	{
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		int i = 0;
		for (int count = groupConfig.ListenerList.Count; i < count; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = groupConfig.ListenerList[i];
			if (tsUiNavigationBehaviorListener == null && tsUiNavigationBehaviorListener2.IsCanFocus())
			{
				tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
			}
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener3 = FindLoopOrLayoutListenerWithoutDefault(groupConfig, tsUiNavigationBehaviorListener2);
			if (tsUiNavigationBehaviorListener3 != null)
			{
				return tsUiNavigationBehaviorListener3;
			}
		}
		return tsUiNavigationBehaviorListener;
	}

	private TsUiNavigationBehaviorListener? FindLoopOrLayoutListenerWithDefault(NavigationGroup groupConfig, TsUiNavigationBehaviorListener defaultListener)
	{
		if (defaultListener.HasDynamicScrollView())
		{
			return FindDynListenerWithDefault(groupConfig, defaultListener);
		}
		if (defaultListener.HasMultiTemplateScrollView())
		{
			return FindMultiTemplateScrollListenerWithDefault(groupConfig, defaultListener);
		}
		return FindLoopListenerWithDefault(groupConfig, defaultListener);
	}

	private List<TsUiNavigationBehaviorListener> GetDynListenerListInGroup(AUIBaseActor baseActor, NavigationGroup groupConfig, UUIDynScrollViewComponent dynScroll)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		bool isNavigateByHierarchyOrder = dynScroll.IsNavigateByHierarchyOrder;
		TArray<UActorComponent> val = (isNavigateByHierarchyOrder ? ULGUIBPLibrary.GetComponentsInChildrenWithHirerarchyIndex(baseActor, TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), true) : ULGUIBPLibrary.GetComponentsInChildren((AActor)(object)baseActor, TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), true));
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		int i = 0;
		for (int num = val.Num(); i < num; i++)
		{
			int num2 = (isNavigateByHierarchyOrder ? i : (num - 1 - i));
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = val.Get(num2) as TsUiNavigationBehaviorListener;
			if (tsUiNavigationBehaviorListener.GroupName == groupConfig.GroupName && tsUiNavigationBehaviorListener.IsCanFocus())
			{
				list.Add(tsUiNavigationBehaviorListener);
			}
		}
		return list;
	}

	private TsUiNavigationBehaviorListener? FindDynListenerWithDefault(NavigationGroup groupConfig, TsUiNavigationBehaviorListener defaultListener)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		UUIScrollViewWithScrollbarComponent? obj = defaultListener.ScrollProxy?.ScrollView;
		UUIDynScrollViewComponent val = (UUIDynScrollViewComponent)(object)((obj is UUIDynScrollViewComponent) ? obj : null);
		TArray<TWeakObjectPtr<AUIBaseActor>> displayItemArray = val.DisplayItemArray;
		int i = 0;
		for (int num = displayItemArray.Num(); i < num; i++)
		{
			List<TsUiNavigationBehaviorListener> dynListenerListInGroup = GetDynListenerListInGroup(displayItemArray.Get(i).Get(), groupConfig, val);
			if (dynListenerListInGroup.Count == 0)
			{
				continue;
			}
			int j = 0;
			for (int count = dynListenerListInGroup.Count; j < count; j++)
			{
				TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = dynListenerListInGroup[j];
				if (tsUiNavigationBehaviorListener2.IsInDynScrollDisplay() && tsUiNavigationBehaviorListener2.IsScrollOrLayoutActor())
				{
					if (tsUiNavigationBehaviorListener == null && tsUiNavigationBehaviorListener2.IsCanFocus())
					{
						tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
					}
					if (tsUiNavigationBehaviorListener2.IsInScrollOrLayoutCanFocus())
					{
						return tsUiNavigationBehaviorListener2;
					}
				}
			}
		}
		return tsUiNavigationBehaviorListener;
	}

	private TsUiNavigationBehaviorListener? FindLoopListenerWithDefault(NavigationGroup groupConfig, TsUiNavigationBehaviorListener defaultListener)
	{
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		AActor scrollOrLayoutActor = defaultListener.GetScrollOrLayoutActor();
		List<TsUiNavigationBehaviorListener> loopScrollSortListenerList = groupConfig.LoopScrollSortListenerList;
		int i = 0;
		for (int count = loopScrollSortListenerList.Count; i < count; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = loopScrollSortListenerList[i];
			if (tsUiNavigationBehaviorListener2.IsScrollOrLayoutActor() && tsUiNavigationBehaviorListener2.IsInNormalScrollDisplayByGridActor() && tsUiNavigationBehaviorListener2.IsInLoopScrollDisplayByGridActor())
			{
				if (tsUiNavigationBehaviorListener == null && tsUiNavigationBehaviorListener2.IsCanFocus())
				{
					tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
				}
				if ((scrollOrLayoutActor == null || tsUiNavigationBehaviorListener2.GetScrollOrLayoutActor() == scrollOrLayoutActor) && tsUiNavigationBehaviorListener2.IsInScrollOrLayoutCanFocus())
				{
					return tsUiNavigationBehaviorListener2;
				}
			}
		}
		return tsUiNavigationBehaviorListener;
	}

	private TsUiNavigationBehaviorListener? FindMultiTemplateScrollListenerWithDefault(NavigationGroup groupConfig, TsUiNavigationBehaviorListener defaultListener)
	{
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		AActor scrollOrLayoutActor = defaultListener.GetScrollOrLayoutActor();
		List<TsUiNavigationBehaviorListener> multiTemplateScrollSortListenerList = groupConfig.MultiTemplateScrollSortListenerList;
		int i = 0;
		for (int count = multiTemplateScrollSortListenerList.Count; i < count; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = multiTemplateScrollSortListenerList[i];
			if (tsUiNavigationBehaviorListener2.IsScrollOrLayoutActor() && tsUiNavigationBehaviorListener2.IsInScrollDisplayByGridActor())
			{
				if (tsUiNavigationBehaviorListener == null && tsUiNavigationBehaviorListener2.IsCanFocus())
				{
					tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
				}
				if ((scrollOrLayoutActor == null || tsUiNavigationBehaviorListener2.GetScrollOrLayoutActor() == scrollOrLayoutActor) && tsUiNavigationBehaviorListener2.IsInScrollOrLayoutCanFocus())
				{
					return tsUiNavigationBehaviorListener2;
				}
			}
		}
		return tsUiNavigationBehaviorListener;
	}

	public TsUiNavigationBehaviorListener? FindSuitableListenerWithoutLayout(NavigationGroup groupConfig)
	{
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		int i = 0;
		for (int count = groupConfig.ListenerList.Count; i < count; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = groupConfig.ListenerList[i];
			if (tsUiNavigationBehaviorListener == null && tsUiNavigationBehaviorListener2.IsCanFocus())
			{
				tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
			}
			if (tsUiNavigationBehaviorListener2.IsInScrollOrLayoutCanFocus())
			{
				return tsUiNavigationBehaviorListener2;
			}
		}
		return tsUiNavigationBehaviorListener;
	}

	public TsUiNavigationBehaviorListener? GetCanFocusInsideListener(TsUiNavigationBehaviorListener listener)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> insideGroupNameSet = listener.GetNavigationGroup().InsideGroupNameSet;
		AActor? insideGroupActor = listener.InsideGroupActor;
		TArray<UActorComponent> componentsInChildrenWithHirerarchyIndex = ULGUIBPLibrary.GetComponentsInChildrenWithHirerarchyIndex((AUIBaseActor)(object)((insideGroupActor is AUIBaseActor) ? insideGroupActor : null), TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), true);
		if (componentsInChildrenWithHirerarchyIndex == null)
		{
			return null;
		}
		int i = 0;
		for (int num = componentsInChildrenWithHirerarchyIndex.Num(); i < num; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = componentsInChildrenWithHirerarchyIndex.Get(i) as TsUiNavigationBehaviorListener;
			if (!StringUtils.IsEmpty(tsUiNavigationBehaviorListener.GroupName) && insideGroupNameSet.Contains(tsUiNavigationBehaviorListener.GroupName) && tsUiNavigationBehaviorListener.IsCanFocus())
			{
				return tsUiNavigationBehaviorListener;
			}
		}
		return null;
	}

	public List<TsUiNavigationBehaviorListener> GetCanFocusInsideListenerList(TsUiNavigationBehaviorListener listener)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> insideGroupNameSet = listener.GetNavigationGroup().InsideGroupNameSet;
		AActor? insideGroupActor = listener.InsideGroupActor;
		TArray<UActorComponent> componentsInChildrenWithHirerarchyIndex = ULGUIBPLibrary.GetComponentsInChildrenWithHirerarchyIndex((AUIBaseActor)(object)((insideGroupActor is AUIBaseActor) ? insideGroupActor : null), TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), true);
		if (componentsInChildrenWithHirerarchyIndex == null)
		{
			return new List<TsUiNavigationBehaviorListener>();
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		int i = 0;
		for (int num = componentsInChildrenWithHirerarchyIndex.Num(); i < num; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = componentsInChildrenWithHirerarchyIndex.Get(i) as TsUiNavigationBehaviorListener;
			if (!StringUtils.IsEmpty(tsUiNavigationBehaviorListener.GroupName) && insideGroupNameSet.Contains(tsUiNavigationBehaviorListener.GroupName) && tsUiNavigationBehaviorListener.IsCanFocus())
			{
				list.Add(tsUiNavigationBehaviorListener);
			}
		}
		return list;
	}

	public bool IsInFocusInsideListenerList(TsUiNavigationBehaviorListener parent, TsUiNavigationBehaviorListener target)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (StringUtils.IsEmpty(target.GroupName))
		{
			return false;
		}
		HashSet<string> insideGroupNameSet = parent.GetNavigationGroup().InsideGroupNameSet;
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(parent.InsideGroupActor, TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), true);
		if (componentsInChildren == null)
		{
			return false;
		}
		if (!insideGroupNameSet.Contains(target.GroupName))
		{
			return false;
		}
		return componentsInChildren.Contains((UActorComponent)(object)target);
	}

	public void JumpInsideNavigationGroup()
	{
		NavigationGroup currentNavigationListenerGroup = GetCurrentNavigationListenerGroup();
		if (currentNavigationListenerGroup == null)
		{
			return;
		}
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		TsUiNavigationBehaviorListener canFocusInsideListener = GetCanFocusInsideListener(currentNavigationFocusListener);
		if (canFocusInsideListener == null)
		{
			List<string> list = new List<string>();
			foreach (string item in currentNavigationListenerGroup.InsideGroupNameSet)
			{
				list.Add(item);
			}
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "[JumpInsideNavigationGroup]查找不到内部有可导航对象", new ReadOnlySpan<(string, object)>(("InsideGroupName", (object)list.ToArray())));
		}
		else
		{
			SwitchNavigationFocus(canFocusInsideListener);
		}
	}

	public void SimulationPointUp(string tag, int configId, Vector2D pivot = null)
	{
		pivot = pivot ?? DefaultPivot;
		TsUiNavigationBehaviorListener currentNavigationActiveListenerByTag = GetCurrentNavigationActiveListenerByTag(tag, isAllowEmpty: true);
		if (currentNavigationActiveListenerByTag == null)
		{
			TsLguiEventSystemActor lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
			if (lguiEventSystemActor != null)
			{
				List<int> list = UiNavigationInputEventData.TryClearUnValidData();
				int i = 0;
				for (int count = list.Count; i < count; i++)
				{
					int pointerId = list[i];
					lguiEventSystemActor.ResetNowIsTriggerPressed(pointerId);
				}
			}
		}
		else
		{
			PointDownUpInternal(currentNavigationActiveListenerByTag, isPress: false, configId, pivot);
		}
	}

	public void SimulationPointUpInside(string tag, int configId, TsUiNavigationBehaviorListener? listener)
	{
		if (listener != null)
		{
			PointDownUpInternal(listener, isPress: false, configId, DefaultPivot);
			return;
		}
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null)
		{
			TsUiNavigationBehaviorListener childListenerByTag = currentNavigationFocusListener.GetChildListenerByTag(tag);
			if (childListenerByTag == null)
			{
				Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "[SimulationPointUpInside]查找不到对应的热键按钮", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
			}
			else
			{
				PointDownUpInternal(childListenerByTag, isPress: false, configId, DefaultPivot);
			}
		}
	}

	private bool PointDownUpInternal(TsUiNavigationBehaviorListener listener, bool isPress, int configId, Vector2D pivot)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (isPress && InMaskState())
		{
			return false;
		}
		TsLguiEventSystemActor lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
		if (lguiEventSystemActor == null)
		{
			return false;
		}
		if (isPress)
		{
			int pointerId = UiNavigationInputEventData.CreateInputEventData(configId, listener);
			return lguiEventSystemActor.SimulationPointerDownUp(pointerId, TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)listener).RootUIComp), isPress: true, pivot.ToUeVector2D(false));
		}
		int pointerId2 = UiNavigationInputEventData.RecycleInputEventData(configId, listener);
		return lguiEventSystemActor.SimulationPointerDownUp(pointerId2, TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)listener).RootUIComp), isPress: false, pivot.ToUeVector2D(false));
	}

	public bool GamepadInteractSimulationPointer(ULGUIBehaviour? selectableComponent, bool isPress)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (selectableComponent == null)
		{
			return false;
		}
		return LguiEventSystemManager.Instance.LguiEventSystemActor?.SimulationPointerDownUp(0, TWeakObjectPtr<UUIItem>.op_Implicit(selectableComponent.RootUIComp), isPress, DefaultPivot.ToUeVector2D(false)) ?? false;
	}

	public void SimulationPointDown(string tag, int configId, Vector2D pivot = null)
	{
		pivot = pivot ?? DefaultPivot;
		TsUiNavigationBehaviorListener currentNavigationActiveListenerByTag = GetCurrentNavigationActiveListenerByTag(tag, isAllowEmpty: true);
		if (currentNavigationActiveListenerByTag != null)
		{
			PointDownUpInternal(currentNavigationActiveListenerByTag, isPress: true, configId, pivot);
		}
	}

	public TsUiNavigationBehaviorListener? SimulationPointDownInside(string tag, int configId)
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener == null)
		{
			return null;
		}
		TsUiNavigationBehaviorListener childListenerByTag = currentNavigationFocusListener.GetChildListenerByTag(tag);
		if (childListenerByTag == null)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "[SimulationPointDownInside]查找不到对应的热键按钮", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
			return null;
		}
		PointDownUpInternal(childListenerByTag, isPress: true, configId, DefaultPivot);
		return childListenerByTag;
	}

	public void FindTarget(ELGUINavigationDirection direction)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null)
		{
			UUISelectableComponent selectableComponent = currentNavigationFocusListener.GetSelectableComponent();
			USceneComponent val = UiNavigationLogic.TryFindNavigationDelegate(direction, selectableComponent);
			if ((object)val != ((ULGUIBehaviour)selectableComponent).RootUIComp.Get())
			{
				TsUiNavigationBehaviorListener listener = ((UActorComponent)val).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) as TsUiNavigationBehaviorListener;
				NavigateScrollTo(listener);
			}
		}
	}

	public void SliderComponentSetValue(string tag, float value)
	{
		TsUiNavigationBehaviorListener currentNavigationActiveListenerByTag = GetCurrentNavigationActiveListenerByTag(tag);
		if (currentNavigationActiveListenerByTag != null)
		{
			HandleSliderComponentValue(currentNavigationActiveListenerByTag.GetSelectableComponent(), value);
		}
	}

	public void SliderInsideComponentSetValue(string tag, float value)
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null)
		{
			TsUiNavigationBehaviorListener focusListenerInsideListenerByTag = GetFocusListenerInsideListenerByTag(currentNavigationFocusListener, tag);
			if (focusListenerInsideListenerByTag == null)
			{
				Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "[SliderInsideComponentSetValue]查找不到对应的热键按钮", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
			}
			else
			{
				HandleSliderComponentValue(focusListenerInsideListenerByTag.GetSelectableComponent(), value);
			}
		}
	}

	public void ScrollbarInsideComponentSetValue(string tag, float value)
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null)
		{
			TsUiNavigationBehaviorListener focusListenerInsideListenerByTag = GetFocusListenerInsideListenerByTag(currentNavigationFocusListener, tag);
			if (focusListenerInsideListenerByTag == null)
			{
				Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "[ScrollbarInsideComponentSetValue]查找不到对应的热键按钮", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
			}
			else
			{
				HandleScrollbarComponentSetValue(focusListenerInsideListenerByTag.GetBehaviorComponent(), value);
			}
		}
	}

	private void HandleScrollbarComponentSetValue(ULGUIBehaviour behavior, float value)
	{
		UUIScrollViewComponent val = (UUIScrollViewComponent)(object)((behavior is UUIScrollViewComponent) ? behavior : null);
		if (val != null)
		{
			if (val.Vertical)
			{
				val.SetVelocity(value * 800f);
			}
			else
			{
				val.SetVelocity((0f - value) * 800f);
			}
		}
	}

	private void HandleVerticalScrollbarComponentSetValue(ULGUIBehaviour behavior, float value)
	{
		UUIScrollViewComponent val = (UUIScrollViewComponent)(object)((behavior is UUIScrollViewComponent) ? behavior : null);
		if (val != null)
		{
			val.SetVerticalVelocity(value * 800f);
		}
	}

	private void HandleHorizontalScrollbarComponentSetValue(ULGUIBehaviour behavior, float value)
	{
		UUIScrollViewComponent val = (UUIScrollViewComponent)(object)((behavior is UUIScrollViewComponent) ? behavior : null);
		if (val != null)
		{
			val.SetHorizontalVelocity(value * 800f);
		}
	}

	private void HandleSliderComponentValue(UUISelectableComponent selectableComponent, float value)
	{
		UUISliderComponent val = (UUISliderComponent)(object)((selectableComponent is UUISliderComponent) ? selectableComponent : null);
		if (val == null)
		{
			return;
		}
		float value2 = val.Value;
		val.SetProgressIncrement(value, val.WholeNumbers, true);
		if (value2 == val.Value)
		{
			if (value > 0f && value2 != val.MaxValue)
			{
				val.SetValueWithAudio(value2 + 1f, true);
			}
			else if (value < 0f && value2 != val.MinValue)
			{
				val.SetValueWithAudio(value2 - 1f, true);
			}
		}
	}

	public void DraggableComponentNavigate(string tag, bool toNext)
	{
		TsUiNavigationBehaviorListener currentNavigationActiveListenerByTag = GetCurrentNavigationActiveListenerByTag(tag);
		if (currentNavigationActiveListenerByTag != null)
		{
			HandleDraggableComponentNavigate(currentNavigationActiveListenerByTag.GetBehaviorComponent(), toNext);
		}
	}

	public void DraggableInsideComponentNavigate(string tag, bool toNext)
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null)
		{
			TsUiNavigationBehaviorListener focusListenerInsideListenerByTag = GetFocusListenerInsideListenerByTag(currentNavigationFocusListener, tag);
			if (focusListenerInsideListenerByTag == null)
			{
				Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "[ScrollbarInsideComponentSetValue]查找不到对应的热键按钮", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
			}
			else
			{
				HandleDraggableComponentNavigate(focusListenerInsideListenerByTag.GetBehaviorComponent(), toNext);
			}
		}
	}

	private void HandleDraggableComponentNavigate(ULGUIBehaviour behavior, bool toNext)
	{
		UUIDraggableComponent val = (UUIDraggableComponent)(object)((behavior is UUIDraggableComponent) ? behavior : null);
		if (val != null)
		{
			if (!toNext)
			{
				val.NotifyNavigateToPrev();
			}
			else
			{
				val.NotifyNavigateToNext();
			}
		}
	}

	public void SwitchNavigationFocus(TsUiNavigationBehaviorListener? listener)
	{
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if (currentViewHandle == null || currentViewHandle.HasGamepadControlMouse() || (LguiEventSystemManager.Instance.LguiEventSystem.navigationComponent == null && GetCurrentNavigationFocusListener() == null && listener == null))
		{
			return;
		}
		UiNavigationGlobalData.IsAllowCrossNavigationGroup = true;
		if (LguiEventSystemManager.Instance.LguiEventSystem.navigationComponent == null)
		{
			ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
			ULGUIEventSystem? lguiEventSystem = LguiEventSystemManager.Instance.LguiEventSystem;
			if (lguiEventSystem != null)
			{
				lguiEventSystem.SetSelectComponent((USceneComponent)null, (ULGUIBaseEventData)(object)pointerEventData, (ELGUIEventFireType)0);
			}
		}
		TsLguiEventSystemActor? lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
		USceneComponent component = listener?.GetSceneComponent();
		lguiEventSystemActor?.UpdateNavigationListener(component);
		if (listener == null)
		{
			UiNavigationViewManager.Instance.GetCurrentViewHandle().UpdateFocus(null);
		}
		UiNavigationGlobalData.IsAllowCrossNavigationGroup = false;
	}

	public bool SwitchNavigationFocusWithDirtyCheck(TsUiNavigationBehaviorListener? listener)
	{
		UiNavigationViewHandle uiNavigationViewHandle = listener?.PanelConfig?.ViewHandle;
		if (uiNavigationViewHandle == null)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[SwitchNavigationFocusWithDirtyCheck]查找不到当前的导航句柄", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		uiNavigationViewHandle?.MarkSwitchNavigationFocusDirty(listener);
		return true;
	}

	public bool SetNavigationFocusForView(UUIItem uiItem, bool checkDirty = false, bool waitListenerActive = false, bool suppressDefaultFind = false)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInTouch())
		{
			if (waitListenerActive)
			{
				UiNavigationViewManager.Instance.SetNavigationFocusForView(uiItem, checkDirty, suppressDefaultFind);
				return true;
			}
			if (uiItem == null || !((UnrealObject)uiItem).IsValid())
			{
				return false;
			}
			object obj;
			if (uiItem == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)uiItem).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null);
			}
			if (!(obj is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener))
			{
				return false;
			}
			if (StringUtils.IsBlank(tsUiNavigationBehaviorListener.GroupName))
			{
				return false;
			}
			NavigationGroup navigationGroup = tsUiNavigationBehaviorListener.GetNavigationGroup();
			if (navigationGroup == null || navigationGroup.GroupType == 2)
			{
				return false;
			}
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "业务设置了导航对象", new ReadOnlySpan<(string, object)>(("名字", (object)uiItem.displayName)));
			if (checkDirty)
			{
				return SwitchNavigationFocusWithDirtyCheck(tsUiNavigationBehaviorListener);
			}
			SwitchNavigationFocus(tsUiNavigationBehaviorListener);
			return true;
		}
		return false;
	}

	public void SetNavigationFocusForViewByRootItem(UUIItem uiItem, string targetGroupName, bool checkDirty = false)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInGamepad() || !((UnrealObject)uiItem).IsValid())
		{
			return;
		}
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(((UActorComponent)uiItem).GetOwner(), TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), true);
		if (componentsInChildren.Num() == 0)
		{
			return;
		}
		int i = 0;
		for (int num = componentsInChildren.Num(); i < num; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = componentsInChildren.Get(i) as TsUiNavigationBehaviorListener;
			if (StringUtils.IsBlank(tsUiNavigationBehaviorListener.GroupName) || tsUiNavigationBehaviorListener.GroupName != targetGroupName)
			{
				continue;
			}
			NavigationGroup navigationGroup = tsUiNavigationBehaviorListener.GetNavigationGroup();
			if (navigationGroup != null && navigationGroup.GroupType != 2)
			{
				Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "业务设置了导航对象", new ReadOnlySpan<(string, object)>(("名字", (object)uiItem.displayName)));
				if (checkDirty)
				{
					SwitchNavigationFocusWithDirtyCheck(tsUiNavigationBehaviorListener);
				}
				else
				{
					SwitchNavigationFocus(tsUiNavigationBehaviorListener);
				}
				break;
			}
		}
	}

	public void ResetNavigationFocusForViewWithDirtyCheck()
	{
		if (!Info.Instance.IsInTouch())
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "业务重置了导航对象", default(ReadOnlySpan<(string, object)>));
			SwitchNavigationFocus(null);
		}
	}

	public void SetNavigationFocusForViewSameGroup(UUIItem uiItem)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInGamepad() || uiItem == null || !((UnrealObject)uiItem).IsValid())
		{
			return;
		}
		object obj;
		if (uiItem == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)uiItem).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null);
		}
		if (!(obj is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener) || StringUtils.IsBlank(tsUiNavigationBehaviorListener.GroupName))
		{
			return;
		}
		NavigationGroup navigationGroup = tsUiNavigationBehaviorListener.GetNavigationGroup();
		if (navigationGroup != null && navigationGroup.GroupType != 2)
		{
			TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
			if (currentNavigationFocusListener == null || !(currentNavigationFocusListener.GroupName != tsUiNavigationBehaviorListener.GroupName))
			{
				Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "业务设置了导航对象", new ReadOnlySpan<(string, object)>(("名字", (object)uiItem.displayName)));
				SwitchNavigationFocus(tsUiNavigationBehaviorListener);
			}
		}
	}

	private void SetNavigationMousePositionForGuide(UUIItem uiItem)
	{
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if (currentViewHandle != null && currentViewHandle.HasGamepadControlMouse())
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "引导设置了光标位置", new ReadOnlySpan<(string, object)>(("名字", (object)uiItem.displayName)));
			GuideNavigationViewHandle = currentViewHandle;
			currentViewHandle.UpdateMousePositionForGuide(uiItem);
		}
	}

	public void RefreshNavigationMousePositionForGuide(UUIItem uiItem)
	{
		if (Info.Instance.IsInGamepad() && uiItem != null && ((UnrealObject)uiItem).IsValid())
		{
			UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
			if (currentViewHandle != null && currentViewHandle.HasGamepadControlMouse())
			{
				currentViewHandle.UpdateMousePositionByItem(uiItem);
			}
		}
	}

	public void SetNavigationFocusForGuide(UUIItem uiItem)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInGamepad() || uiItem == null || !((UnrealObject)uiItem).IsValid())
		{
			return;
		}
		object obj;
		if (uiItem == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)uiItem).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null);
		}
		if (!(obj is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener))
		{
			SetNavigationMousePositionForGuide(uiItem);
			return;
		}
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if (currentViewHandle != null && currentViewHandle.HasGamepadControlMouse())
		{
			SetNavigationMousePositionForGuide(uiItem);
		}
		if (StringUtils.IsBlank(tsUiNavigationBehaviorListener.GroupName))
		{
			return;
		}
		NavigationGroup navigationGroup = tsUiNavigationBehaviorListener.GetNavigationGroup();
		if (navigationGroup != null && navigationGroup.GroupType != 2)
		{
			if (navigationGroup.GroupType == 0)
			{
				Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "引导设置了导航对象", new ReadOnlySpan<(string, object)>(("名字", (object)uiItem.displayName)));
				SwitchNavigationFocus(tsUiNavigationBehaviorListener);
			}
			else
			{
				Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "引导设置了非导航对象", new ReadOnlySpan<(string, object)>(("名字", (object)uiItem.displayName)));
				UiNavigationModel.Instance.SetGuideFocusListener(tsUiNavigationBehaviorListener);
			}
		}
	}

	public void SetNavigationMousePositionForView(UUIItem uiItem)
	{
		if (Info.Instance.IsInGamepad() && uiItem != null && ((UnrealObject)uiItem).IsValid())
		{
			UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
			if (currentViewHandle != null && currentViewHandle.HasGamepadControlMouse())
			{
				Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "业务设置了模拟光标位置", new ReadOnlySpan<(string, object)>(("名字", (object)uiItem.displayName)));
				currentViewHandle.UpdateMousePositionByItem(uiItem);
			}
		}
	}

	public void MarkViewHandleRefreshNavigationDirtyByItem(UUIItem uiItem)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInTouch() || uiItem == null || !((UnrealObject)uiItem).IsValid())
		{
			return;
		}
		object obj;
		if (uiItem == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)uiItem).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null);
		}
		if (obj is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener && !StringUtils.IsBlank(tsUiNavigationBehaviorListener.GroupName))
		{
			NavigationGroup navigationGroup = tsUiNavigationBehaviorListener.GetNavigationGroup();
			if (navigationGroup != null && navigationGroup.GroupType != 2)
			{
				Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "业务刷新界面导航对象查找", new ReadOnlySpan<(string, object)>(("名字", (object)uiItem.displayName)));
				tsUiNavigationBehaviorListener.PanelConfig?.ViewHandle?.MarkRefreshNavigationDirty();
			}
		}
	}

	public void MarkViewHandleRefreshNavigationDirtyByListener(TsUiNavigationBehaviorListener? listener)
	{
		if (!Info.Instance.IsInTouch())
		{
			listener?.PanelConfig?.ViewHandle?.MarkRefreshNavigationDirty();
		}
	}

	public void ResetNavigationFocusForGuide()
	{
		GuideNavigationViewHandle?.ResetNavigationFocusForGuide();
		GuideNavigationViewHandle = null;
		UiNavigationModel.Instance.ResetGuideFocusListener();
	}

	public UUIItem? GetNoneTagNavigateItemByUiItem(UUIItem uiItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(((UActorComponent)uiItem).GetOwner(), TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), true);
		if (componentsInChildren == null)
		{
			return null;
		}
		for (int num = componentsInChildren.Num() - 1; num >= 0; num--)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = componentsInChildren.Get(num) as TsUiNavigationBehaviorListener;
			if (tsUiNavigationBehaviorListener.TagArray != null && tsUiNavigationBehaviorListener.TagArray.Num() <= 0 && tsUiNavigationBehaviorListener.IsCanFocus())
			{
				return TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)tsUiNavigationBehaviorListener).RootUIComp);
			}
		}
		return null;
	}

	public TsUiNavigationBehaviorListener? GetFocusListenerInsideListenerByTag(TsUiNavigationBehaviorListener listener, string tag)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		AActor val = listener.InsideActorMap.GetValueOrDefault(tag);
		if (val == null)
		{
			val = ((UActorComponent)listener).GetOwner();
		}
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(val, TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), true);
		if (componentsInChildren == null)
		{
			return null;
		}
		for (int num = componentsInChildren.Num() - 1; num >= 0; num--)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = componentsInChildren.Get(num) as TsUiNavigationBehaviorListener;
			TArray<string> tagArray = tsUiNavigationBehaviorListener.TagArray;
			if (tagArray != null && tagArray.Contains(tag) && tsUiNavigationBehaviorListener.IsCanFocus())
			{
				return tsUiNavigationBehaviorListener;
			}
		}
		return null;
	}

	public List<TsUiNavigationBehaviorListener> GetMarkBookActiveListenerList(NavigationGroup? groupConfig)
	{
		if (groupConfig == null)
		{
			return new List<TsUiNavigationBehaviorListener>();
		}
		if (groupConfig.GroupType != 1)
		{
			return new List<TsUiNavigationBehaviorListener>();
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		int i = 0;
		for (int count = groupConfig.ListenerList.Count; i < count; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = groupConfig.ListenerList[i];
			if (tsUiNavigationBehaviorListener.IsListenerActive())
			{
				list.Add(tsUiNavigationBehaviorListener);
			}
		}
		return list;
	}

	public void ActiveTextInput(string tag)
	{
		TsUiNavigationBehaviorListener currentNavigationActiveListenerByTag = GetCurrentNavigationActiveListenerByTag(tag);
		if (currentNavigationActiveListenerByTag != null)
		{
			ULGUIBehaviour behaviorComponent = currentNavigationActiveListenerByTag.GetBehaviorComponent();
			((UUITextInputComponent)((behaviorComponent is UUITextInputComponent) ? behaviorComponent : null)).ActivateInputText();
		}
	}

	public void ActiveTextInputInside(string tag)
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null)
		{
			TsUiNavigationBehaviorListener focusListenerInsideListenerByTag = GetFocusListenerInsideListenerByTag(currentNavigationFocusListener, tag);
			if (focusListenerInsideListenerByTag != null)
			{
				ULGUIBehaviour behaviorComponent = focusListenerInsideListenerByTag.GetBehaviorComponent();
				((UUITextInputComponent)((behaviorComponent is UUITextInputComponent) ? behaviorComponent : null)).ActivateInputText();
			}
		}
	}

	public void HandleCommonConsumeNavigation(string tag)
	{
		if (StringUtils.IsBlank(tag))
		{
			return;
		}
		NavigationGroup currentNavigationListenerGroup = GetCurrentNavigationListenerGroup();
		if (currentNavigationListenerGroup == null)
		{
			return;
		}
		string text = ((!string.IsNullOrEmpty(tag)) ? currentNavigationListenerGroup.GroupNameMap.GetValueOrDefault(tag) : currentNavigationListenerGroup.NextGroupName);
		if (StringUtils.IsEmpty(text))
		{
			return;
		}
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		NavigationGroup activeNavigationGroupByNameCheckAll = currentViewHandle.GetActiveNavigationGroupByNameCheckAll(text);
		if (activeNavigationGroupByNameCheckAll == null)
		{
			return;
		}
		if (activeNavigationGroupByNameCheckAll.ActiveListenerList.Count > 1)
		{
			if (ChangeFocusListenerByGroupName(currentViewHandle, text))
			{
				activeNavigationGroupByNameCheckAll.PrevGroupName = currentNavigationListenerGroup.GroupName;
			}
		}
		else if (activeNavigationGroupByNameCheckAll.ActiveListenerList.Count == 1)
		{
			TsUiNavigationBehaviorListener focusListener = currentViewHandle.GetFocusListener();
			bool flag = focusListener.IsInScrollOrLayoutCanFocus();
			TsUiNavigationBehaviorListener listener = activeNavigationGroupByNameCheckAll.ActiveListenerList[0];
			ClickButtonInternal(listener);
			if (flag && !focusListener.IsInScrollOrLayoutCanFocus())
			{
				MarkViewHandleRefreshNavigationDirty();
			}
		}
	}

	public void HandleCommonConsumeNavigationToLast(string tag)
	{
		if (StringUtils.IsBlank(tag))
		{
			return;
		}
		NavigationGroup currentNavigationListenerGroup = GetCurrentNavigationListenerGroup();
		if (currentNavigationListenerGroup == null)
		{
			return;
		}
		string text = ((!string.IsNullOrEmpty(tag)) ? currentNavigationListenerGroup.GroupNameMap.GetValueOrDefault(tag) : currentNavigationListenerGroup.NextGroupName);
		if (StringUtils.IsEmpty(text))
		{
			return;
		}
		NavigationGroup activeNavigationGroupByNameCheckAll = UiNavigationViewManager.Instance.GetCurrentViewHandle().GetActiveNavigationGroupByNameCheckAll(text);
		if (activeNavigationGroupByNameCheckAll != null)
		{
			TsUiNavigationBehaviorListener lastCanNavigationListenerInGroup = GetLastCanNavigationListenerInGroup(activeNavigationGroupByNameCheckAll);
			if (lastCanNavigationListenerInGroup != null)
			{
				NavigateScrollTo(lastCanNavigationListenerInGroup);
				SwitchNavigationFocus(lastCanNavigationListenerInGroup);
				activeNavigationGroupByNameCheckAll.PrevGroupName = currentNavigationListenerGroup.GroupName;
			}
		}
	}

	public void HandleCommonConsumeNavigationInside()
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener == null)
		{
			return;
		}
		List<TsUiNavigationBehaviorListener> canFocusInsideListenerList = GetCanFocusInsideListenerList(currentNavigationFocusListener);
		if (canFocusInsideListenerList.Count > 1)
		{
			TsUiNavigationBehaviorListener listener = canFocusInsideListenerList[0];
			SwitchNavigationFocus(listener);
		}
		else if (canFocusInsideListenerList.Count == 1)
		{
			bool flag = currentNavigationFocusListener.IsInScrollOrLayoutCanFocus();
			TsUiNavigationBehaviorListener listener2 = canFocusInsideListenerList[0];
			ClickButtonInternal(listener2);
			if (flag && !currentNavigationFocusListener.IsInScrollOrLayoutCanFocus())
			{
				MarkViewHandleRefreshNavigationDirty();
			}
		}
	}

	public bool IsGamepadHitListenerUseDrag()
	{
		if (!Info.Instance.IsInGamepad())
		{
			return false;
		}
		return UiNavigationViewManager.Instance.GetCurrentViewHandle().IsGamepadHitListenerUseDrag();
	}

	public void SimulationPointerTrigger(bool isPress)
	{
		TsLguiEventSystemActor lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
		if (lguiEventSystemActor != null)
		{
			lguiEventSystemActor.SimulationPointerTrigger(0, isPress);
			UiNavigationViewManager.Instance.GetCurrentViewHandle()?.SetGamepadMouseTrigger(isPress);
		}
	}

	public void GamepadControlMouseMoveForward(float value)
	{
		UiNavigationViewManager.Instance.GetCurrentViewHandle()?.SetGamepadMouseMoveForward(value);
	}

	public void GamepadControlMouseMoveRight(float value)
	{
		UiNavigationViewManager.Instance.GetCurrentViewHandle()?.SetGamepadMouseMoveRight(value);
	}

	public void RepeatCursorMove()
	{
		if (Info.Instance.IsInGamepad())
		{
			UiNavigationModel.Instance?.RepeatMove();
		}
	}

	private bool InMaskState()
	{
		if (!UiLayer.Instance.IsInMask())
		{
			return !ReConnectModel.Instance.IsRpcEmpty();
		}
		return true;
	}

	public List<TsUiNavigationBehaviorListener> GetDynamicScrollListenerListByListener(TsUiNavigationBehaviorListener listener)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		NavigationGroup navigationGroup = listener.GetNavigationGroup();
		if (navigationGroup == null)
		{
			return new List<TsUiNavigationBehaviorListener>();
		}
		UUIScrollViewWithScrollbarComponent? obj = listener.ScrollProxy?.ScrollView;
		UUIDynScrollViewComponent val = (UUIDynScrollViewComponent)(object)((obj is UUIDynScrollViewComponent) ? obj : null);
		TArray<TWeakObjectPtr<AUIBaseActor>> displayItemArray = val.DisplayItemArray;
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		int i = 0;
		for (int num = displayItemArray.Num(); i < num; i++)
		{
			TWeakObjectPtr<AUIBaseActor> val2 = displayItemArray.Get(i);
			List<TsUiNavigationBehaviorListener> dynListenerListInGroup = GetDynListenerListInGroup(TWeakObjectPtr<AUIBaseActor>.op_Implicit(val2), navigationGroup, val);
			list.AddRange(dynListenerListInGroup);
		}
		return list;
	}

	public void NotifyNavigationMousePositionDragState(bool state)
	{
		if (!Info.Instance.IsInTouch())
		{
			UiNavigationViewManager.Instance.GetCurrentViewHandle()?.NotifyNavigationMousePositionDragState(state);
		}
	}

	public bool IsNavigationMousePositionDragging()
	{
		if (Info.Instance.IsInTouch())
		{
			return false;
		}
		return UiNavigationViewManager.Instance.GetCurrentViewHandle()?.IsNavigationMousePositionDragging() ?? false;
	}

	public void SetLockUseDragState(bool lockState)
	{
		if (!Info.Instance.IsInTouch())
		{
			UiNavigationViewManager.Instance.GetCurrentViewHandle()?.SetLockUseDragState(lockState);
		}
	}

	public void SetLockUseDragStateByPanelItem(UUIItem uiItem, bool lockState)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInTouch() && uiItem != null && ((UnrealObject)uiItem).IsValid())
		{
			object obj;
			if (uiItem == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)uiItem).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationPanelConfig.StaticClass())) : null);
			}
			if (obj is TsUiNavigationPanelConfig { ViewHandle: { } viewHandle })
			{
				viewHandle.SetLockUseDragState(lockState);
			}
		}
	}

	public Vector2D? GetMouseViewportPosition()
	{
		if (!Info.Instance.IsInGamepad())
		{
			return null;
		}
		return UiNavigationViewManager.Instance.GetCurrentViewHandle()?.GetMouseViewportPosition();
	}

	public static UiNavigationNewController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new UiNavigationNewController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiNavigationNewController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
