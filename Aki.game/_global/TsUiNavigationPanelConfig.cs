using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.UiNavigation.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/UiNavigation/New/TsUiNavigationPanelConfig.TsUiNavigationPanelConfig_C")]
public class TsUiNavigationPanelConfig : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public NavigationGroup? TsScrollBarGroup;

	public UiNavigationViewHandle? ViewHandle;

	public bool IsInActive;

	public bool LastFindResultWasWaitingScrollAnimation;

	private SpecialPanelHandleBase? PanelHandle;

	private List<Action> ViewHandleCacheFunctionList = new List<Action>();

	private int IncId;

	private FindActionBase? FindAction;

	private Dictionary<int, bool>? DynamicListenerIndexMap;

	public HashSet<HotKeyItem>? HotKeyItemSet;

	private Dictionary<HotKeyViewDefine.ELogicMode, bool>? CacheHotKeyStateMap;

	public Dictionary<EHotKeyCacheKey, Action<HotKeyItem>>? CacheHotKeyComponentCallbackMap;

	private UUIItem? GamepadMouseItemInternal;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/UiNavigation/New/TsUiNavigationPanelConfig.TsUiNavigationPanelConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ViewName;

	private static int __PropertyOffset_Independent;

	private static int __PropertyOffset_IsChildPanel;

	private static int __PropertyOffset_NeedCacheListener;

	private static int __PropertyOffset_DefaultNavigationActor;

	private TArray<AActor>? _DefaultNavigationActor;

	private static int __PropertyOffset_DynamicListenerConfigMap;

	private TMap<string, SNavigationDynamicListenerConfig>? _DynamicListenerConfigMap;

	private static int __PropertyOffset_NormalGroup;

	private TArray<SNavigationGroup>? _NormalGroup;

	private static int __PropertyOffset_BookmarkGroup;

	private TArray<SNavigationGroup>? _BookmarkGroup;

	private static int __PropertyOffset_ScrollBarGroup;

	private SNavigationGroup? _ScrollBarGroup;

	private static int __PropertyOffset_AllowNavigateInKeyBoard;

	private static int __PropertyOffset_FirstFindFromSubPanelWhenFindNone;

	private static int __PropertyOffset_InteractiveTag;

	private static int __PropertyOffset_GamepadMouseActor;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ViewName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ViewName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Independent
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Independent);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Independent) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsChildPanel
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsChildPanel);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsChildPanel) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool NeedCacheListener
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedCacheListener);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedCacheListener) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<AActor> DefaultNavigationActor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DefaultNavigationActor ?? (_DefaultNavigationActor = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultNavigationActor, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<string, SNavigationDynamicListenerConfig> DynamicListenerConfigMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DynamicListenerConfigMap ?? (_DynamicListenerConfigMap = new TMap<string, SNavigationDynamicListenerConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicListenerConfigMap, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<SNavigationGroup> NormalGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NormalGroup ?? (_NormalGroup = new TArray<SNavigationGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalGroup, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<SNavigationGroup> BookmarkGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BookmarkGroup ?? (_BookmarkGroup = new TArray<SNavigationGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_BookmarkGroup, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SNavigationGroup ScrollBarGroup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ScrollBarGroup ?? (_ScrollBarGroup = new SNavigationGroup(((UnrealObject)this).NativePtr + __PropertyOffset_ScrollBarGroup, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SNavigationGroup.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ScrollBarGroup, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool AllowNavigateInKeyBoard
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AllowNavigateInKeyBoard);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AllowNavigateInKeyBoard) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool FirstFindFromSubPanelWhenFindNone
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstFindFromSubPanelWhenFindNone);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstFindFromSubPanelWhenFindNone) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string InteractiveTag
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractiveTag));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractiveTag), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? GamepadMouseActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GamepadMouseActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GamepadMouseActor), (IUnrealUObject)(object)value);
		}
	}

	public bool IsGamepadControlMouse
	{
		get
		{
			if (!Independent)
			{
				return false;
			}
			if (GamepadMouseActor == null)
			{
				return false;
			}
			return ((UnrealObject)GamepadMouseActor).IsValid();
		}
	}

	public UUIItem? GamepadMouseItem
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (GamepadMouseItemInternal == null)
			{
				AActor? gamepadMouseActor = GamepadMouseActor;
				UActorComponent obj = ((gamepadMouseActor != null) ? gamepadMouseActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
				GamepadMouseItemInternal = (UUIItem?)(object)((obj is UUIItem) ? obj : null);
			}
			return GamepadMouseItemInternal;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void AwakeBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationPanelConfig) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AwakeBP"), StaticClass(), ref num, ref num2))
		{
			AwakeBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void AwakeBP_Implementation()
	{
		if (GlobalData.GameInstance != null)
		{
			InitDefaultParam();
			InitDynamicListenerIndexMap();
			InitPanelHandle();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void StartBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationPanelConfig) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("StartBP"), StaticClass(), ref num, ref num2))
		{
			StartBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void StartBP_Implementation()
	{
		if (GlobalData.GameInstance != null)
		{
			NavigationViewCreate();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnEnableBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationPanelConfig) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnEnableBP"), StaticClass(), ref num, ref num2))
		{
			OnEnableBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnEnableBP_Implementation()
	{
		if (GlobalData.GameInstance != null)
		{
			IsInActive = true;
			HandleAddPanel();
			HandleUIActivePanel();
			HandleChildUIActivePanel();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnDisableBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationPanelConfig) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnDisableBP"), StaticClass(), ref num, ref num2))
		{
			OnDisableBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnDisableBP_Implementation()
	{
		if (GlobalData.GameInstance != null)
		{
			IsInActive = false;
			HandleAddPanel();
			HandleUIActivePanel();
			HandleChildUIActivePanel();
			if (LastFindResultWasWaitingScrollAnimation)
			{
				ViewHandle?.NotifyWaitingScrollPanelHidden();
			}
		}
	}

	private void HandleUIActivePanel()
	{
		if (Independent)
		{
			HandleViewHandleFunction(() =>
			{
				ViewHandle?.SetIsActive(IsInActive);
			});
		}
	}

	private void HandleAddPanel()
	{
		if (IsInActive)
		{
			ViewHandle?.SetCurrentAddPanel(this);
		}
	}

	private void HandleChildUIActivePanel()
	{
		if (IsChildPanel && Independent)
		{
			ViewHandle?.SetIsUsable(IsInActive);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnPreDestroyBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationPanelConfig) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnPreDestroyBP"), StaticClass(), ref num, ref num2))
		{
			OnPreDestroyBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnPreDestroyBP_Implementation()
	{
		if (GlobalData.GameInstance != null)
		{
			PanelHandle?.Clear();
			NavigationViewDestroy();
			ViewHandle = null;
		}
	}

	private void InitDefaultParam()
	{
		HotKeyItemSet = new HashSet<HotKeyItem>();
	}

	private void InitDynamicListenerIndexMap()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		DynamicListenerIndexMap = new Dictionary<int, bool>();
		Enumerator<string, SNavigationDynamicListenerConfig> enumerator = DynamicListenerConfigMap.Values.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SNavigationDynamicListenerConfig current = enumerator.Current;
				if ((UnrealScriptStructProxy)(object)current != (UnrealScriptStructProxy)null)
				{
					DynamicListenerIndexMap[current.Index] = current.NeedWaitRegister;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void NavigationViewCreate()
	{
		IncId = ++UiNavigationUtil.IncId;
		EventSystem.Instance.Emit<int, AActor>(EEventName.NavigationViewCreate, IncId, ((UActorComponent)this).GetOwner());
	}

	private void NavigationViewDestroy()
	{
		EventSystem.Instance.Emit<int, AActor>(EEventName.NavigationViewDestroy, IncId, ((UActorComponent)this).GetOwner());
	}

	private Dictionary<string, NavigationGroup> GetGroupMap()
	{
		Dictionary<string, NavigationGroup> dictionary = new Dictionary<string, NavigationGroup>();
		int i = 0;
		for (int num = NormalGroup.Num(); i < num; i++)
		{
			SNavigationGroup ref_Unsafe = TArrayExtensions.GetRef_Unsafe<SNavigationGroup>(NormalGroup, i);
			ref_Unsafe.GroupType = 0;
			NavigationGroup value = new NavigationGroup(ref_Unsafe);
			dictionary[ref_Unsafe.GroupName] = value;
		}
		int j = 0;
		for (int num2 = BookmarkGroup.Num(); j < num2; j++)
		{
			SNavigationGroup ref_Unsafe2 = TArrayExtensions.GetRef_Unsafe<SNavigationGroup>(BookmarkGroup, j);
			ref_Unsafe2.GroupType = 1;
			NavigationGroup value2 = new NavigationGroup(ref_Unsafe2);
			dictionary[ref_Unsafe2.GroupName] = value2;
		}
		if ((UnrealScriptStructProxy)(object)ScrollBarGroup != (UnrealScriptStructProxy)null)
		{
			ScrollBarGroup.GroupType = 2;
			TsScrollBarGroup = new NavigationGroup(ScrollBarGroup);
			dictionary[ScrollBarGroup.GroupName] = TsScrollBarGroup;
		}
		return dictionary;
	}

	private void InitPanelHandle()
	{
		PanelHandle = NavigationPanelHandleCreator.GetPanelHandle(InteractiveTag);
		if (PanelHandle != null)
		{
			PanelHandle.Init();
			PanelHandle.SetGroupMap(GetGroupMap());
			PanelHandle.SetDefaultNavigationListenerList(DefaultNavigationActor);
		}
	}

	private void HandleViewHandleFunction(Action handleFunction)
	{
		if (ViewHandle != null)
		{
			handleFunction();
			return;
		}
		if (ViewHandleCacheFunctionList == null)
		{
			ViewHandleCacheFunctionList = new List<Action>();
		}
		ViewHandleCacheFunctionList.Add(handleFunction);
	}

	private void ExecuteViewHandleFunction()
	{
		if (ViewHandleCacheFunctionList == null)
		{
			return;
		}
		foreach (Action viewHandleCacheFunction in ViewHandleCacheFunctionList)
		{
			viewHandleCacheFunction();
		}
		ViewHandleCacheFunctionList = new List<Action>();
	}

	public void RegisterNavigationListener(TsUiNavigationBehaviorListener listener)
	{
		if (PanelHandle == null)
		{
			return;
		}
		PanelHandle.AddListener(listener);
		listener.GetNavigationComponent().SetPanelHandle(PanelHandle);
		listener.GetNavigationComponent().Start();
		if (StringUtils.IsEmpty(listener.GroupName))
		{
			return;
		}
		NavigationGroup navigationGroup = PanelHandle.GetNavigationGroup(listener.GroupName);
		if (navigationGroup == null)
		{
			return;
		}
		navigationGroup.AddListener(listener);
		if (navigationGroup.GroupType == 2)
		{
			HandleViewHandleFunction(() =>
			{
				ViewHandle?.MarkRefreshScrollDataDirty();
			});
		}
	}

	public void DynamicListenerConfigHandle(TsUiNavigationBehaviorListener listener)
	{
		if (PanelHandle == null)
		{
			return;
		}
		string dynamicTag = listener.DynamicTag;
		if (StringUtils.IsBlank(dynamicTag))
		{
			return;
		}
		SNavigationDynamicListenerConfig valueOrDefault = DynamicListenerConfigMap.GetValueOrDefault(dynamicTag);
		if ((UnrealScriptStructProxy)(object)valueOrDefault == (UnrealScriptStructProxy)null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("导航组名字", listener.GroupName);
			buffer[1] = ("ViewName", ViewName);
			instance.Warn((ELogModule)152, (ELogAuthor)10, "导航监听组件找不到对应的动态配置", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (valueOrDefault.LayoutActor != null)
		{
			listener.LayoutActor = valueOrDefault.LayoutActor;
		}
		if (valueOrDefault.ScrollActor != null)
		{
			listener.ScrollViewActor = valueOrDefault.ScrollActor;
		}
		if (!StringUtils.IsBlank(listener.GroupName) && PanelHandle.GetNavigationGroup(listener.GroupName) != null)
		{
			PanelHandle.ReplaceDefaultNavigationListener(listener, valueOrDefault.Index);
		}
	}

	public void UnRegisterNavigationListener(TsUiNavigationBehaviorListener listener)
	{
		if (PanelHandle != null)
		{
			PanelHandle.TryRemoveListener(listener);
		}
	}

	public void SetViewHandle(UiNavigationViewHandle? viewHandle)
	{
		ViewHandle = viewHandle;
		ExecuteViewHandleFunction();
	}

	public NavigationGroup? GetNavigationGroup(string groupName)
	{
		return PanelHandle?.GetNavigationGroup(groupName);
	}

	public TsUiNavigationBehaviorListener? GetFocusListener()
	{
		return ViewHandle?.GetFocusListener();
	}

	public SpecialPanelHandleBase GetPanelHandle()
	{
		return PanelHandle;
	}

	private void CommonFindNavigationLogic(FindNavigationResult result)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsAllowNavigate())
		{
			result.Result = EFindNavigationResult.CantFocus;
			return;
		}
		UUIItem val = ((ULGUIBehaviour)this).RootUIComp.Get();
		if (val == null)
		{
			return;
		}
		if (!val.IsUIActiveInHierarchy())
		{
			result.Result = EFindNavigationResult.CantFocus;
			return;
		}
		if (FindAction != null)
		{
			FindAction.FindNavigation(result);
			if (result.IsFinishFind())
			{
				Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "结束导航行为", new ReadOnlySpan<(string, object)>(("动作", (object)FindAction.GetType().Name)));
				FindAction = null;
			}
			return;
		}
		UiNavigationViewHandle? viewHandle = ViewHandle;
		if (viewHandle != null && viewHandle.IsWaitToFindDynamicGrid)
		{
			NavigationDynamicScrollViewFindContext dynamicScrollViewNavigationContext = ViewHandle.GetDynamicScrollViewNavigationContext();
			UUIScrollViewWithScrollbarComponent scrollView = dynamicScrollViewNavigationContext.ScrollView;
			UUIDynScrollViewComponent val2 = (UUIDynScrollViewComponent)(object)((scrollView is UUIDynScrollViewComponent) ? scrollView : null);
			if (!val2.IsAllDisplayItemUpdateCompleted())
			{
				result.Result = EFindNavigationResult.DynamicScrollViewNotReady;
				return;
			}
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = UiNavigationModeModule.FindDynamicScrollViewNavigationComponent(dynamicScrollViewNavigationContext);
			if (tsUiNavigationBehaviorListener != null && tsUiNavigationBehaviorListener.IsCanFocus())
			{
				result.Result = EFindNavigationResult.CanFocus;
				result.Listener = tsUiNavigationBehaviorListener;
				val2.NavigateScrollToUIItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)tsUiNavigationBehaviorListener).RootUIComp), dynamicScrollViewNavigationContext.Reversed, dynamicScrollViewNavigationContext.WrapMode);
				ViewHandle.ClearDynamicScrollViewNavigationContext();
				return;
			}
			TsUiNavigationBehaviorListener? lastListener = dynamicScrollViewNavigationContext.LastListener;
			if (lastListener != null && lastListener.IsCanFocus())
			{
				result.Result = EFindNavigationResult.CanFocus;
				result.Listener = dynamicScrollViewNavigationContext.LastListener;
				ViewHandle.ClearDynamicScrollViewNavigationContext();
				return;
			}
		}
		result.Result = EFindNavigationResult.None;
	}

	public void CommonFindNavigationByListener(FindNavigationResult result, TsUiNavigationBehaviorListener? listener, bool needWaitRegister)
	{
		if (listener == null)
		{
			if (needWaitRegister)
			{
				result.Result = EFindNavigationResult.WaitDynamicListener;
			}
			else
			{
				result.Result = EFindNavigationResult.None;
			}
			return;
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = listener;
		if (listener.IsScrollOrLayoutActor())
		{
			if (!listener.IsScrollOrLayoutActive())
			{
				result.Result = EFindNavigationResult.None;
				return;
			}
			NavigationGroup navigationGroup = listener.GetNavigationGroup();
			if ((navigationGroup == null || navigationGroup.WaitScrollAnimation) && listener.IsInScrollOrLayoutAnimation())
			{
				result.Result = EFindNavigationResult.LoopOrLayoutAnimation;
				return;
			}
			if (listener.HasDynamicScrollView())
			{
				UUIScrollViewWithScrollbarComponent? obj = listener.ScrollProxy?.ScrollView;
				UUIDynScrollViewComponent val = (UUIDynScrollViewComponent)(object)((obj is UUIDynScrollViewComponent) ? obj : null);
				if (val == null || !val.IsAllDisplayItemUpdateCompleted())
				{
					result.Result = EFindNavigationResult.DynamicScrollViewNotReady;
					return;
				}
			}
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = PanelHandle?.GetLoopOrLayoutListener(listener);
			if (tsUiNavigationBehaviorListener2 == null)
			{
				result.Result = EFindNavigationResult.None;
				return;
			}
			tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
		}
		else
		{
			NavigationGroup? navigationGroup2 = listener.GetNavigationGroup();
			if (navigationGroup2 != null && navigationGroup2.SuitableListenerByNoDynamic)
			{
				TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener3 = PanelHandle?.GetSuitableListenerWithoutLayout(listener);
				if (tsUiNavigationBehaviorListener3 != null)
				{
					tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener3;
				}
			}
		}
		if (!tsUiNavigationBehaviorListener.IsCanFocus())
		{
			result.Result = EFindNavigationResult.None;
			return;
		}
		if (!tsUiNavigationBehaviorListener.IsRegisterToPanelConfig())
		{
			result.Result = EFindNavigationResult.WaitRegisterToPanelConfig;
			return;
		}
		result.Result = EFindNavigationResult.CanFocus;
		result.Listener = tsUiNavigationBehaviorListener;
	}

	public void FindSuitableNavigation(bool isDefault)
	{
		FindNavigationResult findNavigationResult = new FindNavigationResult();
		CommonFindNavigationLogic(findNavigationResult);
		if (findNavigationResult.Result == EFindNavigationResult.None)
		{
			List<TsUiNavigationBehaviorListener> list = PanelHandle?.GetSuitableNavigationListenerList(isDefault);
			if (list != null)
			{
				int i = 0;
				for (int count = list.Count; i < count; i++)
				{
					TsUiNavigationBehaviorListener listener = list[i];
					bool needWaitRegister = DynamicListenerIndexMap?.GetValueOrDefault(i, defaultValue: true) ?? true;
					CommonFindNavigationByListener(findNavigationResult, listener, needWaitRegister);
					if (findNavigationResult.Result != EFindNavigationResult.None)
					{
						break;
					}
				}
			}
			if (findNavigationResult.Result == EFindNavigationResult.None)
			{
				findNavigationResult.Result = EFindNavigationResult.CantFocus;
			}
		}
		LastFindResultWasWaitingScrollAnimation = IsWaitingScrollAnimationResult(findNavigationResult.Result);
		PanelHandle?.NotifyFindResult(findNavigationResult);
		ViewHandle?.NotifySuitableNavigation(findNavigationResult);
	}

	private static bool IsWaitingScrollAnimationResult(EFindNavigationResult value)
	{
		if (value != EFindNavigationResult.WaitDynamicListener && value != EFindNavigationResult.LoopOrLayoutAnimation && value != EFindNavigationResult.DynamicScrollViewNotReady)
		{
			return value == EFindNavigationResult.WaitRegisterToPanelConfig;
		}
		return true;
	}

	public void SetFindNavigationAction(FindActionBase findAction)
	{
		FindAction = findAction;
		Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "新增导航行为", new ReadOnlySpan<(string, object)>(("动作", (object)findAction.GetType().Name)));
	}

	private bool CheckReFindCondition()
	{
		if (ViewHandle == null)
		{
			return false;
		}
		if (!IsInActive && Independent)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[ReFindNavigation]独立界面刚刚隐藏,触发导航对象取消不做通知处理", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (ViewHandle.HasNavigationButDisActive())
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "[ReFindNavigation]界面已经处于HasNavigationButDisActive状态,触发导航对象取消不做通知处理", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!Independent && !ViewHandle.GetIsActive())
		{
			return false;
		}
		return true;
	}

	public void ReFindNavigation()
	{
		if (CheckReFindCondition())
		{
			ViewHandle?.MarkRefreshNavigationDirty();
		}
	}

	public void ReFindScrollbar()
	{
		if (ViewHandle != null)
		{
			ViewHandle.FindNextScrollData();
		}
	}

	public void TryFindScrollbar()
	{
		if (ViewHandle != null)
		{
			ViewHandle.TryFindScrollData();
		}
	}

	public void FindNavigationInNoneState()
	{
		if (ViewHandle != null && ViewHandle.IsNonNavigation())
		{
			ViewHandle.MarkResetCurrentPanelDirty();
			ViewHandle.MarkRefreshNavigationDirty();
		}
	}

	public bool IsAllowNavigate()
	{
		bool flag = Info.Instance.IsInGamepad();
		return AllowNavigateInKeyBoard | flag;
	}

	public bool CanOverrideFindNavigation(ELGUINavigationDirection direction, TsUiNavigationBehaviorListener lastListener, TsUiNavigationBehaviorListener? targetListener)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (PanelHandle == null)
		{
			return false;
		}
		return PanelHandle.CanOverrideFindNavigation(direction, lastListener, targetListener);
	}

	public TsUiNavigationBehaviorListener? HandleOverrideFindNavigation(ELGUINavigationDirection direction, TsUiNavigationBehaviorListener lastListener, TsUiNavigationBehaviorListener? targetListener)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (PanelHandle == null)
		{
			return null;
		}
		return PanelHandle.HandleOverrideFindNavigation(direction, lastListener, targetListener);
	}

	public TsUiNavigationBehaviorListener? HandleAfterFindOpposite(ELGUINavigationDirection direction, TsUiNavigationBehaviorListener lastListener, TsUiNavigationBehaviorListener? targetListener, bool isPositive)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (PanelHandle == null)
		{
			return null;
		}
		return PanelHandle.HandleAfterFindOpposite(direction, lastListener, targetListener, isPositive);
	}

	public void AddHotKeyItem(HotKeyItem hotKeyItem)
	{
		HotKeyItemSet?.Add(hotKeyItem);
		HandleAsyncHotKeyState(hotKeyItem);
	}

	private void HandleAsyncHotKeyState(HotKeyItem hotKeyItem)
	{
		foreach (KeyValuePair<HotKeyViewDefine.ELogicMode, bool> item in GetOrCreateCacheHotKeyStateMap())
		{
			HotKeyViewDefine.ELogicMode key = item.Key;
			bool value = item.Value;
			foreach (HotKeyComponent item2 in hotKeyItem.GetHotKeyComponentArray())
			{
				item2?.SetVisibleMode(key, value);
				if (ViewHandle != null)
				{
					item2?.RefreshSelfHotKeyState(ViewHandle);
					item2?.RefreshSelfHotKeyText(ViewHandle);
				}
			}
		}
		if (CacheHotKeyComponentCallbackMap == null)
		{
			return;
		}
		foreach (Action<HotKeyItem> value2 in CacheHotKeyComponentCallbackMap.Values)
		{
			value2(hotKeyItem);
		}
	}

	private Dictionary<HotKeyViewDefine.ELogicMode, bool> GetOrCreateCacheHotKeyStateMap()
	{
		if (CacheHotKeyStateMap == null)
		{
			CacheHotKeyStateMap = new Dictionary<HotKeyViewDefine.ELogicMode, bool>();
		}
		return CacheHotKeyStateMap;
	}

	public void DeleteKeyItem(HotKeyItem hotKeyItem)
	{
		HotKeyItemSet?.Remove(hotKeyItem);
	}

	public void SetHotKeyVisibleMode(HotKeyViewDefine.ELogicMode mode, bool active)
	{
		GetOrCreateCacheHotKeyStateMap()[mode] = active;
		if (HotKeyItemSet == null || HotKeyItemSet == null)
		{
			return;
		}
		foreach (HotKeyItem item in HotKeyItemSet)
		{
			foreach (HotKeyComponent item2 in item.GetHotKeyComponentArray())
			{
				item2?.SetVisibleMode(mode, active);
			}
		}
	}

	public void NotifyListenerFocus(TsUiNavigationBehaviorListener listener)
	{
		if (ViewHandle == null)
		{
			HandleViewHandleFunction(() =>
			{
				NotifyListenerFocus(listener);
			});
		}
		else if (ViewHandle.IsListenerCanFocusByPanelConfig && IsAllowNavigate())
		{
			ViewHandle.UpdateFocus(listener);
		}
	}

	public void UpdateHotKeyTextForce(TArray<string> tagArray, string text)
	{
		foreach (HotKeyItem item in HotKeyItemSet)
		{
			foreach (HotKeyComponent item2 in item.GetHotKeyComponentArray())
			{
				string text2 = item2?.GetBindButtonTag();
				if (tagArray.Contains(text2))
				{
					item2?.SetHotKeyDescTextForce(text);
				}
			}
		}
	}

	public List<TsUiNavigationBehaviorListener> GetListenerListByTag(string tag)
	{
		return PanelHandle?.GetListenerListByTag(tag) ?? new List<TsUiNavigationBehaviorListener>();
	}

	public void RefreshHotKeyComponents()
	{
		if (HotKeyItemSet == null)
		{
			return;
		}
		foreach (HotKeyItem item in HotKeyItemSet)
		{
			foreach (HotKeyComponent item2 in item.GetHotKeyComponentArray())
			{
				item2?.RefreshSelfHotKeyState(ViewHandle);
				item2?.RefreshSelfHotKeyText(ViewHandle);
			}
		}
	}

	public void RefreshHotKeyTextId()
	{
		if (HotKeyItemSet == null)
		{
			return;
		}
		foreach (HotKeyItem item in HotKeyItemSet)
		{
			foreach (HotKeyComponent item2 in item.GetHotKeyComponentArray())
			{
				item2?.RefreshSelfHotKeyText(ViewHandle);
			}
		}
	}

	public void MarkToFindDynamicGrid(NavigationDynamicScrollViewFindContext navigationDynamicScrollViewFindInfo)
	{
		ViewHandle?.SetDynamicScrollViewNavigationContext(navigationDynamicScrollViewFindInfo);
		ViewHandle?.MarkRefreshNavigationDirty();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/UiNavigation/New/TsUiNavigationPanelConfig.TsUiNavigationPanelConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsUiNavigationPanelConfig()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsUiNavigationPanelConfig(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsUiNavigationPanelConfig(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_AwakeBP_Implementation()
	{
		AwakeBP_Implementation();
	}

	protected virtual void __CPPCALL_StartBP_Implementation()
	{
		StartBP_Implementation();
	}

	protected virtual void __CPPCALL_OnEnableBP_Implementation()
	{
		OnEnableBP_Implementation();
	}

	protected virtual void __CPPCALL_OnDisableBP_Implementation()
	{
		OnDisableBP_Implementation();
	}

	protected virtual void __CPPCALL_OnPreDestroyBP_Implementation()
	{
		OnPreDestroyBP_Implementation();
	}
}
