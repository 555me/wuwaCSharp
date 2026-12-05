using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.UiNavigation.Enum;
using AkiClient.Game.Aki.Data.UiNavigation.Struct;
using CSharpScript.Game.Module.UiNavigation;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/UiNavigation/New/TsUiNavigationBehaviorListener.TsUiNavigationBehaviorListener_C")]
public class TsUiNavigationBehaviorListener : UUINavigationBehaviour, IUnrealUObject, IUnrealObject
{
	public UiNavigationScrollProxy? ScrollProxy;

	private UUILayoutBase? LayoutBase;

	private TsUiNavigationTextChangeListener? TextChangeComponent;

	public TsUiNavigationPanelConfig? PanelConfig;

	private bool InNavigation;

	private Dictionary<string, TsUiNavigationBehaviorListener>? ChildTagMap;

	private NavigationSelectableBase? NavigationComponent;

	private bool IsAwakeCalled;

	private bool IsStartCalled;

	private bool IsInitLayout;

	public bool IsFocusScrollbar;

	private UUIInturnAnimController? AnimController;

	private bool IsInitAnimController;

	public AActor? DynamicGridActor;

	public int InstanceId;

	public UiNavigationModeModule? ModeModule;

	private UiNavigationCursorModule? CursorModule;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/UiNavigation/New/TsUiNavigationBehaviorListener.TsUiNavigationBehaviorListener_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_GroupName;

	private static int __PropertyOffset_TagArray;

	private TArray<string>? _TagArray;

	private static int __PropertyOffset_ExitTagPriority;

	private static int __PropertyOffset_ShieldHotKeyIndexArray;

	private TArray<int>? _ShieldHotKeyIndexArray;

	private static int __PropertyOffset_ScrollViewActor;

	private static int __PropertyOffset_GridBaseActor;

	private static int __PropertyOffset_LayoutActor;

	private static int __PropertyOffset_HotKeyTipsTextIdMap;

	private TMap<EHotKeyNameStateType, string>? _HotKeyTipsTextIdMap;

	private static int __PropertyOffset_ClickPivot;

	private static int __PropertyOffset_InsideGroupActor;

	private static int __PropertyOffset_InsideActorMap;

	private TMap<string, AActor>? _InsideActorMap;

	private static int __PropertyOffset_ScrollbarIndex;

	private static int __PropertyOffset_InteractiveTag;

	private static int __PropertyOffset_InteractiveParam;

	private TArray<string>? _InteractiveParam;

	private static int __PropertyOffset_DynamicTag;

	private static int __PropertyOffset_OpenAdsorbed;

	private static int __PropertyOffset_AdsorbedDistance;

	private static int __PropertyOffset_AdsorbedPivot;

	private static int __PropertyOffset_IsUseDrag;

	private static int __PropertyOffset_IsUsePool;

	private static int __PropertyOffset_NavigateTolerance;

	private static int __PropertyOffset_NavigateToleranceReverse;

	private static int __PropertyOffset_NavigationMode;

	private SNavigationMode? _NavigationMode;

	private static int __PropertyOffset_Cursor;

	private SNavigationCursor? _Cursor;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string GroupName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroupName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroupName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> TagArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TagArray ?? (_TagArray = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_TagArray, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int ExitTagPriority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitTagPriority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitTagPriority) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> ShieldHotKeyIndexArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ShieldHotKeyIndexArray ?? (_ShieldHotKeyIndexArray = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_ShieldHotKeyIndexArray, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? ScrollViewActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScrollViewActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScrollViewActor), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AUIBaseActor? GridBaseActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AUIBaseActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GridBaseActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GridBaseActor), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? LayoutActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LayoutActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LayoutActor), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<EHotKeyNameStateType, string> HotKeyTipsTextIdMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HotKeyTipsTextIdMap ?? (_HotKeyTipsTextIdMap = new TMap<EHotKeyNameStateType, string>(((UnrealObject)this).NativePtr + __PropertyOffset_HotKeyTipsTextIdMap, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector2D ClickPivot
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClickPivot));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClickPivot), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? InsideGroupActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InsideGroupActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InsideGroupActor), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<string, AActor> InsideActorMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _InsideActorMap ?? (_InsideActorMap = new TMap<string, AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_InsideActorMap, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ScrollbarIndex
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScrollbarIndex);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScrollbarIndex) = value;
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
	public TArray<string> InteractiveParam
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _InteractiveParam ?? (_InteractiveParam = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_InteractiveParam, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string DynamicTag
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicTag));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicTag), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool OpenAdsorbed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenAdsorbed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenAdsorbed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float AdsorbedDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdsorbedDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdsorbedDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector2D AdsorbedPivot
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdsorbedPivot));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdsorbedPivot), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsUseDrag
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseDrag);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseDrag) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsUsePool
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUsePool);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUsePool) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float NavigateTolerance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigateTolerance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigateTolerance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float NavigateToleranceReverse
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigateToleranceReverse);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigateToleranceReverse) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SNavigationMode NavigationMode
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NavigationMode ?? (_NavigationMode = new SNavigationMode(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationMode, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SNavigationMode.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_NavigationMode, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SNavigationCursor Cursor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Cursor ?? (_Cursor = new SNavigationCursor(((UnrealObject)this).NativePtr + __PropertyOffset_Cursor, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SNavigationCursor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Cursor, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void AwakeBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AwakeBP"), StaticClass(), ref num, ref num2))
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
			InstanceId = UiNavigationGlobalData.GetListenerInstanceId();
			AwakeInit();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void StartBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("StartBP"), StaticClass(), ref num, ref num2))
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
			StartInit();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnNotifyNavigationEnterBP(ULGUIPointerEventData? eventData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnNotifyNavigationEnterBP"), StaticClass(), ref num, ref num2))
		{
			OnNotifyNavigationEnterBP_Implementation(eventData);
			return;
		}
		__OnNotifyNavigationEnterBP_FunctionParams* ptr = (__OnNotifyNavigationEnterBP_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__OnNotifyNavigationEnterBP_FunctionParams)ptr).eventData = ((eventData != null) ? ((UnrealObject)eventData).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void OnNotifyNavigationEnterBP_Implementation(ULGUIPointerEventData? eventData)
	{
		if (GlobalData.GameInstance != null && !StringUtils.IsBlank(GroupName))
		{
			TsUiNavigationPanelConfig? panelConfig = PanelConfig;
			if (panelConfig != null && panelConfig.IsAllowNavigate() && eventData != null && GetNavigationComponent().HandlePointerEnter(eventData))
			{
				SetListenerInNavigation();
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnNotifyNavigationSelectBP(ULGUIPointerEventData? eventData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnNotifyNavigationSelectBP"), StaticClass(), ref num, ref num2))
		{
			OnNotifyNavigationSelectBP_Implementation(eventData);
			return;
		}
		__OnNotifyNavigationSelectBP_FunctionParams* ptr = (__OnNotifyNavigationSelectBP_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__OnNotifyNavigationSelectBP_FunctionParams)ptr).eventData = ((eventData != null) ? ((UnrealObject)eventData).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void OnNotifyNavigationSelectBP_Implementation(ULGUIPointerEventData? eventData)
	{
		if (GlobalData.GameInstance == null || StringUtils.IsBlank(GroupName))
		{
			return;
		}
		TsUiNavigationPanelConfig? panelConfig = PanelConfig;
		if (panelConfig != null && panelConfig.IsAllowNavigate() && eventData != null)
		{
			if (!GetNavigationComponent().HandlePointerSelect(eventData))
			{
				UiNavigationLogic.UpdateSameNavigationListener(this);
			}
			else
			{
				SetListenerInNavigation();
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool OnCheckCanSetNavigationBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnCheckCanSetNavigationBP"), StaticClass(), ref num, ref num2))
		{
			return OnCheckCanSetNavigationBP_Implementation();
		}
		__OnCheckCanSetNavigationBP_FunctionParams* ptr = (__OnCheckCanSetNavigationBP_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__OnCheckCanSetNavigationBP_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool OnCheckCanSetNavigationBP_Implementation()
	{
		if (ScrollProxy == null)
		{
			return InNavigation;
		}
		if (!ScrollProxy.HasLoopScrollView())
		{
			return InNavigation;
		}
		int loopScrollViewNavigationIndex = ScrollProxy.GetLoopScrollViewNavigationIndex();
		if (loopScrollViewNavigationIndex == -1)
		{
			return InNavigation;
		}
		if (UiNavigationGlobalData.IsAllowLoopScrollInteractHighlight)
		{
			if (loopScrollViewNavigationIndex == ((UUINavigationBehaviour)this).LoopScrollViewGridIndex)
			{
				return InNavigation;
			}
			return false;
		}
		if (loopScrollViewNavigationIndex != ((UUINavigationBehaviour)this).LoopScrollViewGridIndex)
		{
			return InNavigation;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool OnCheckLoopScrollChangeNavigationBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnCheckLoopScrollChangeNavigationBP"), StaticClass(), ref num, ref num2))
		{
			return OnCheckLoopScrollChangeNavigationBP_Implementation();
		}
		__OnCheckLoopScrollChangeNavigationBP_FunctionParams* ptr = (__OnCheckLoopScrollChangeNavigationBP_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__OnCheckLoopScrollChangeNavigationBP_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool OnCheckLoopScrollChangeNavigationBP_Implementation()
	{
		if (ScrollProxy == null)
		{
			return false;
		}
		return ScrollProxy.CheckLoopScrollChangeNavigation();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnEnableBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnEnableBP"), StaticClass(), ref num, ref num2))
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
			TryReStartInit();
			UiNavigationViewManager.Instance.RefreshCurrentHotKey();
			RefreshPanelConfig();
			TryFindScrollbar();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnDisableBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnDisableBP"), StaticClass(), ref num, ref num2))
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
			UiNavigationViewManager.Instance.RefreshCurrentHotKey();
			DisActiveHandle();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnNotifyInteractiveBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnNotifyInteractiveBP"), StaticClass(), ref num, ref num2))
		{
			OnNotifyInteractiveBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnNotifyInteractiveBP_Implementation()
	{
		if (GlobalData.GameInstance != null)
		{
			GetNavigationComponent().SetIsInteractive(value: true);
			UiNavigationViewManager.Instance.RefreshCurrentHotKey();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnNotifyNotInteractiveBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnNotifyNotInteractiveBP"), StaticClass(), ref num, ref num2))
		{
			OnNotifyNotInteractiveBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnNotifyNotInteractiveBP_Implementation()
	{
		if (GlobalData.GameInstance != null)
		{
			GetNavigationComponent().SetIsInteractive(value: false);
			UiNavigationViewManager.Instance.RefreshCurrentHotKey();
			DisActiveHandle();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnPreDestroyBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationBehaviorListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnPreDestroyBP"), StaticClass(), ref num, ref num2))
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
			DisActiveHandle();
			UnBindLoopScrollView();
			UnRegisterListenerToPanel();
			NavigationComponent?.Clear();
			PanelConfig = null;
			LayoutBase = null;
			ScrollProxy = null;
		}
	}

	private void AwakeInit()
	{
		if (!IsAwakeCalled)
		{
			InNavigation = false;
			ModeModule = new UiNavigationModeModule(this);
			CursorModule = new UiNavigationCursorModule(Cursor);
			ChildTagMap = new Dictionary<string, TsUiNavigationBehaviorListener>();
			CreateNavigationComponent();
			RegisterListenerToPanel();
			IsAwakeCalled = true;
		}
	}

	private void StartInit()
	{
		if (!IsStartCalled)
		{
			SetTextChangeComponent();
			InitInsideGroupActor();
			NotifyParentListener(this);
			RegisterListenerToPanel();
			InitScrollViewAndLayout();
			UiNavigationViewManager.Instance.RefreshCurrentHotKey();
			RefreshPanelConfig();
			IsStartCalled = true;
		}
	}

	private void TryReStartInit()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (IsUsePool && IsStartCalled && PanelConfig != null)
		{
			UUIItem val = ((ULGUIBehaviour)PanelConfig).RootUIComp.Get();
			if (!((UnrealObject)PanelConfig).IsValid() || val == null || !((UnrealObject)val).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("GroupName", GroupName);
				buffer[1] = ("Name", ((ULGUIBehaviour)this).RootUIComp.Get().displayName);
				instance.Info((ELogModule)149, (ELogAuthor)10, "可能存在从对象池获取的情况[TsUiNavigationBehaviorListener]", (ReadOnlySpan<(string, object)>)buffer);
				IsStartCalled = false;
				ScrollProxy = null;
				IsInitLayout = false;
				PanelConfig = null;
				StartInit();
			}
		}
	}

	private void InitScrollViewAndLayout()
	{
		InitScrollView();
		InitLayout();
	}

	private void InitAnimController()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitAnimController)
		{
			IsInitAnimController = true;
			if (ScrollProxy != null)
			{
				AnimController = ScrollProxy.GetInturnAnimController();
			}
			if (LayoutBase != null)
			{
				UUILayoutBase? layoutBase = LayoutBase;
				UActorComponent obj = ((layoutBase != null) ? ((UActorComponent)layoutBase).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
				AnimController = (UUIInturnAnimController?)(object)((obj is UUIInturnAnimController) ? obj : null);
			}
		}
	}

	private void InitScrollView()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (ScrollViewActor != null && ScrollProxy == null)
		{
			ScrollProxy = new UiNavigationScrollProxy();
			ScrollProxy.InitScrollView(ScrollViewActor, this);
			DynamicGridActor = ScrollProxy.GetDynamicGridActor();
			BindLoopScrollView();
			if (ScrollProxy.ScrollView == null)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("节点", ((ULGUIBehaviour)this).RootUIComp.Get().displayName);
				instance.Error((ELogModule)149, (ELogAuthor)10, "找不到滚动列表组件", new ReadOnlySpan<(string, object)>(in reference));
			}
		}
	}

	private void InitLayout()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (LayoutActor != null && !IsInitLayout)
		{
			UActorComponent componentByClass = LayoutActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
			LayoutBase = (UUILayoutBase?)(object)((componentByClass is UUILayoutBase) ? componentByClass : null);
			IsInitLayout = true;
			if (LayoutBase == null)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("节点", ((ULGUIBehaviour)this).RootUIComp.Get().displayName);
				instance.Error((ELogModule)149, (ELogAuthor)10, "找不到循环滚动列表组件", new ReadOnlySpan<(string, object)>(in reference));
			}
		}
	}

	private void TryFindScrollbar()
	{
		if (PanelConfig != null)
		{
			PanelConfig.TryFindScrollbar();
		}
	}

	private void DisActiveHandle()
	{
		if (PanelConfig != null)
		{
			if (InNavigation)
			{
				InNavigation = false;
				PanelConfig.ReFindNavigation();
			}
			if (IsFocusScrollbar)
			{
				PanelConfig.ReFindScrollbar();
			}
		}
	}

	private void SetTextChangeComponent()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)this).GetOwner();
		TextChangeComponent = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationTextChangeListener.StaticClass())) : null) as TsUiNavigationTextChangeListener;
	}

	private void NotifyParentListener(TsUiNavigationBehaviorListener listener)
	{
		UiNavigationLogic.FindUpNavigationListener(((UActorComponent)this).GetOwner())?.RegisterChildListener(listener);
	}

	public void RegisterChildListener(TsUiNavigationBehaviorListener listener)
	{
		TArray<string> tagArray = listener.TagArray;
		if (tagArray != null)
		{
			int i = 0;
			for (int num = tagArray.Num(); i < num; i++)
			{
				string text = tagArray.Get(i);
				if (text != null)
				{
					ChildTagMap[text] = listener;
				}
			}
		}
		NotifyParentListener(listener);
	}

	private void InitInsideGroupActor()
	{
		if (InsideGroupActor == null)
		{
			InsideGroupActor = ((UActorComponent)this).GetOwner();
		}
	}

	private void BindLoopScrollView()
	{
		if (ScrollProxy != null)
		{
			UUISelectableComponent selectableComponent = GetSelectableComponent();
			ScrollProxy.BindScrollView(selectableComponent);
		}
	}

	private void UnBindLoopScrollView()
	{
		if (ScrollProxy != null)
		{
			UUISelectableComponent selectableComponent = GetSelectableComponent();
			ScrollProxy.UnBindScrollView(selectableComponent);
		}
	}

	public bool HasNormalScrollView()
	{
		if (ScrollProxy == null)
		{
			return false;
		}
		return ScrollProxy.HasNormalScrollView();
	}

	public bool HasLoopScrollView()
	{
		if (ScrollProxy == null)
		{
			return false;
		}
		return ScrollProxy.HasLoopScrollView();
	}

	public bool HasDynamicScrollView()
	{
		if (ScrollProxy == null)
		{
			return false;
		}
		return ScrollProxy.HasDynamicScrollView();
	}

	public bool HasMultiTemplateScrollView()
	{
		if (ScrollProxy == null)
		{
			return false;
		}
		return ScrollProxy.HasMultiTemplateScrollView();
	}

	private void RegisterListenerToPanel()
	{
		if (PanelConfig == null)
		{
			PanelConfig = UiNavigationLogic.FindUiNavigationPanelConfig(((UActorComponent)this).GetOwner());
			if (PanelConfig != null)
			{
				PanelConfig.RegisterNavigationListener(this);
				PanelConfig.DynamicListenerConfigHandle(this);
			}
		}
	}

	private void UnRegisterListenerToPanel()
	{
		if (PanelConfig != null)
		{
			PanelConfig.UnRegisterNavigationListener(this);
		}
	}

	private void RefreshPanelConfig()
	{
		if (!StringUtils.IsBlank(GroupName) && PanelConfig != null)
		{
			PanelConfig.FindNavigationInNoneState();
		}
	}

	private void CreateNavigationComponent()
	{
		if (NavigationComponent != null)
		{
			return;
		}
		List<string> list = new List<string>();
		if (InteractiveParam != null)
		{
			int i = 0;
			for (int num = InteractiveParam.Num(); i < num; i++)
			{
				string text = InteractiveParam.Get(i);
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
		}
		NavigationComponent = NavigationSelectableCreator.CreateNavigationBehavior(((UActorComponent)this).GetOwner(), InteractiveTag, list);
		NavigationComponent?.SetListener(this);
		NavigationComponent?.Init();
	}

	public NavigationSelectableBase GetNavigationComponent()
	{
		if (NavigationComponent == null)
		{
			CreateNavigationComponent();
		}
		return NavigationComponent;
	}

	public UUISelectableComponent? GetSelectableComponent()
	{
		ULGUIBehaviour behaviorComponent = GetBehaviorComponent();
		return (UUISelectableComponent?)(object)((behaviorComponent is UUISelectableComponent) ? behaviorComponent : null);
	}

	public ULGUIBehaviour GetBehaviorComponent()
	{
		return GetNavigationComponent().GetSelectable();
	}

	public USceneComponent? GetSceneComponent()
	{
		return (USceneComponent?)(object)GetBehaviorComponent().GetRootComponent();
	}

	public TsUiNavigationBehaviorListener? GetChildListenerByTag(string tag)
	{
		if (ChildTagMap == null || !ChildTagMap.TryGetValue(tag, out TsUiNavigationBehaviorListener value))
		{
			return null;
		}
		return value;
	}

	public bool IsScrollOrLayoutActor()
	{
		InitScrollViewAndLayout();
		if (ScrollProxy?.ScrollView != null || LayoutBase != null)
		{
			return true;
		}
		return false;
	}

	public AActor? GetScrollOrLayoutActor()
	{
		if (ScrollViewActor != null)
		{
			return ScrollViewActor;
		}
		if (LayoutActor != null)
		{
			return LayoutActor;
		}
		return null;
	}

	public bool IsScrollOrLayoutActive()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		InitScrollViewAndLayout();
		if (ScrollProxy != null)
		{
			return ScrollProxy.IsScrollViewActive();
		}
		if (LayoutBase != null)
		{
			return ((ULGUIBehaviour)LayoutBase).RootUIComp.Get().IsUIActiveInHierarchy();
		}
		return false;
	}

	public bool IsInScrollOrLayoutAnimation()
	{
		InitAnimController();
		UUIInturnAnimController? animController = AnimController;
		if (animController == null)
		{
			return false;
		}
		return animController.IsPlaying();
	}

	public bool IsInNormalScrollDisplayByGridActor()
	{
		if (!HasNormalScrollView())
		{
			return true;
		}
		if (GridBaseActor == null)
		{
			return true;
		}
		return ScrollProxy.IsInNormalScrollDisplayByGridActor(GridBaseActor);
	}

	public bool IsInLoopScrollDisplay()
	{
		if (ScrollProxy == null)
		{
			return true;
		}
		return ScrollProxy.IsInLoopScrollDisplay(((UUINavigationBehaviour)this).LoopScrollViewGridIndex);
	}

	public bool IsInLoopScrollDisplayByGridActor()
	{
		if (ScrollProxy == null)
		{
			return true;
		}
		return ScrollProxy.IsInLoopScrollDisplayByGridActor(GridBaseActor);
	}

	public bool IsInDynScrollDisplay()
	{
		if (ScrollProxy == null)
		{
			return true;
		}
		return ScrollProxy.IsInDynScrollDisplay(GridBaseActor);
	}

	public bool IsInScrollDisplayByGridActor()
	{
		if (ScrollProxy == null)
		{
			return true;
		}
		return ScrollProxy.IsScrollDisplayByGridActor(GridBaseActor);
	}

	public bool IsInScrollOrLayoutCanFocus()
	{
		return GetNavigationComponent()?.CanFocusInScrollOrLayout() ?? false;
	}

	public bool IsCanFocus()
	{
		return GetNavigationComponent()?.CanFocus() ?? false;
	}

	public bool IsRegisterToPanelConfig()
	{
		return IsStartCalled;
	}

	public bool IsListenerActive()
	{
		return GetNavigationComponent()?.IsActive() ?? false;
	}

	public bool IsIgnoreScrollOrLayoutCheckInSwitchGroup()
	{
		return GetNavigationComponent()?.IsIgnoreScrollOrLayoutCheckInSwitchGroup() ?? false;
	}

	public void ResetNavigationState()
	{
		InNavigation = false;
		PanelConfig?.ViewHandle?.ResetNavigationDirty(InstanceId);
		UpdateNavigationState();
		UpdateLoopNavigationIndex(-1);
		NotifyUnFocusListener();
	}

	public void ActiveNavigationState(bool isSameListener)
	{
		InNavigation = true;
		UpdateNavigationState();
		UpdateLoopNavigationIndex(((UUINavigationBehaviour)this).LoopScrollViewGridIndex);
		NotifyFocusListener(isSameListener);
	}

	private void UpdateNavigationState()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ULGUIBehaviour behaviorComponent = GetBehaviorComponent();
		if (behaviorComponent != null && ((UnrealObject)behaviorComponent).IsValid())
		{
			UUISelectableComponent val = (UUISelectableComponent)(object)((behaviorComponent is UUISelectableComponent) ? behaviorComponent : null);
			if (val != null)
			{
				val.SetSelectionState(val.GetSelectionState());
				val.ApplySelectionState(true);
			}
		}
	}

	private void UpdateLoopNavigationIndex(int gridIndex)
	{
		if (ScrollViewActor != null && ScrollProxy != null)
		{
			ScrollProxy.SetLoopScrollViewNavigationIndex(gridIndex);
		}
	}

	private void NotifyUnFocusListener()
	{
		ULGUIBehaviour behaviorComponent = GetBehaviorComponent();
		UUISelectableComponent val = (UUISelectableComponent)(object)((behaviorComponent is UUISelectableComponent) ? behaviorComponent : null);
		if (val != null)
		{
			val.NotifyUnFocusListener();
		}
	}

	private void NotifyFocusListener(bool isSameListener)
	{
		NavigationSelectableBase navigationComponent = GetNavigationComponent();
		navigationComponent.NotifyFocusListener(isSameListener);
		ULGUIBehaviour selectable = navigationComponent.GetSelectable();
		UUISelectableComponent val = (UUISelectableComponent)(object)((selectable is UUISelectableComponent) ? selectable : null);
		if (val != null)
		{
			val.NotifyFocusListener();
		}
	}

	private void SetListenerInNavigation()
	{
		if (UiNavigationGlobalData.IsAllowCrossNavigationGroup)
		{
			UiNavigationGlobalData.IsAllowCrossNavigationGroup = false;
			PanelConfig?.NotifyListenerFocus(this);
		}
		else if (!InNavigation || !IsInLoopScrollDisplay())
		{
			PanelConfig?.NotifyListenerFocus(this);
		}
	}

	public NavigationGroup? GetNavigationGroup()
	{
		return PanelConfig?.GetNavigationGroup(GroupName);
	}

	public bool IsSelectedToggle()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		UUISelectableComponent? selectableComponent = GetSelectableComponent();
		UUIExtendToggle val = (UUIExtendToggle)(object)((selectableComponent is UUIExtendToggle) ? selectableComponent : null);
		if (val == null)
		{
			return false;
		}
		return (int)val.ToggleState == 1;
	}

	public void NotifyTextChangeByComponent(string notifyText)
	{
		if (PanelConfig != null)
		{
			PanelConfig.UpdateHotKeyTextForce(TagArray, notifyText);
		}
	}

	public string GetTipsTextIdByState()
	{
		return GetNavigationComponent().GetTipsTextId();
	}

	public TsUiNavigationTextChangeListener GetTextChangeComponent()
	{
		return TextChangeComponent;
	}

	public USceneComponent? FindNavigation(ELGUINavigationDirection direction)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)direction == 0)
		{
			return GetSceneComponent();
		}
		if ((int)direction == 6)
		{
			USceneComponent val = ModeModule.FindActorByDirection((ELGUINavigationDirection)1);
			if (val != null && val != GetSceneComponent())
			{
				return val;
			}
			return ModeModule.FindActorByDirection((ELGUINavigationDirection)3);
		}
		if ((int)direction == 5)
		{
			USceneComponent val2 = ModeModule.FindActorByDirection((ELGUINavigationDirection)2);
			if (val2 != null && val2 != GetSceneComponent())
			{
				return val2;
			}
			return ModeModule.FindActorByDirection((ELGUINavigationDirection)4);
		}
		return ModeModule.FindActorByDirection(direction);
	}

	public FVector2D GetCursorOffset()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CursorModule.GetCursorOffset();
	}

	public int GetCursorRotation()
	{
		return CursorModule.GetCursorRotation();
	}

	public FVector2D GetBoundOffset()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CursorModule.GetBoundOffset();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/UiNavigation/New/TsUiNavigationBehaviorListener.TsUiNavigationBehaviorListener_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsUiNavigationBehaviorListener()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsUiNavigationBehaviorListener(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsUiNavigationBehaviorListener(nint NativeObjectPtr)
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

	protected unsafe virtual void __CPPCALL_OnNotifyNavigationEnterBP_Implementation(__OnNotifyNavigationEnterBP_FunctionParams* __Params)
	{
		ULGUIPointerEventData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(((__OnNotifyNavigationEnterBP_FunctionParams)__Params).eventData);
		OnNotifyNavigationEnterBP_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_OnNotifyNavigationSelectBP_Implementation(__OnNotifyNavigationSelectBP_FunctionParams* __Params)
	{
		ULGUIPointerEventData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(((__OnNotifyNavigationSelectBP_FunctionParams)__Params).eventData);
		OnNotifyNavigationSelectBP_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_OnCheckCanSetNavigationBP_Implementation(__OnCheckCanSetNavigationBP_FunctionParams* __Params)
	{
		((__OnCheckCanSetNavigationBP_FunctionParams)__Params).__Result = OnCheckCanSetNavigationBP_Implementation();
	}

	protected unsafe virtual void __CPPCALL_OnCheckLoopScrollChangeNavigationBP_Implementation(__OnCheckLoopScrollChangeNavigationBP_FunctionParams* __Params)
	{
		((__OnCheckLoopScrollChangeNavigationBP_FunctionParams)__Params).__Result = OnCheckLoopScrollChangeNavigationBP_Implementation();
	}

	protected virtual void __CPPCALL_OnEnableBP_Implementation()
	{
		OnEnableBP_Implementation();
	}

	protected virtual void __CPPCALL_OnDisableBP_Implementation()
	{
		OnDisableBP_Implementation();
	}

	protected virtual void __CPPCALL_OnNotifyInteractiveBP_Implementation()
	{
		OnNotifyInteractiveBP_Implementation();
	}

	protected virtual void __CPPCALL_OnNotifyNotInteractiveBP_Implementation()
	{
		OnNotifyNotInteractiveBP_Implementation();
	}

	protected virtual void __CPPCALL_OnPreDestroyBP_Implementation()
	{
		OnPreDestroyBP_Implementation();
	}
}
