using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Cursor;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Ui/LguiEventSystem/TsLguiEventSystemActor.TsLguiEventSystemActor_C")]
public class TsLguiEventSystemActor : ALGUIEventSystemActor, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __InputTrigger_FunctionParams
	{
		[FieldOffset(0)]
		public bool triggerPress;

		[FieldOffset(1)]
		public byte mouseButtonType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 3)]
	protected ref struct __InputNavigation_FunctionParams
	{
		[FieldOffset(0)]
		public byte direction;

		[FieldOffset(1)]
		public bool pressOrRelease;

		[FieldOffset(2)]
		public bool forceNavigation;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __InputTriggerForNavigation_FunctionParams
	{
		[FieldOffset(0)]
		public bool triggerPress;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InputScroll_FunctionParams
	{
		[FieldOffset(0)]
		public float axisValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __InputTouchTrigger_FunctionParams
	{
		[FieldOffset(0)]
		public bool touchPress;

		[FieldOffset(4)]
		public int touchId;

		[FieldOffset(8)]
		public FVector touchPointPosition;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InputTouchMove_FunctionParams
	{
		[FieldOffset(0)]
		public int touchId;

		[FieldOffset(4)]
		public FVector touchPointPosition;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetNowHitComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetPointerEventData_FunctionParams
	{
		[FieldOffset(0)]
		public float pointerId;

		[FieldOffset(4)]
		public bool createIfNotExist;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsPointerEventDataLineTrace_FunctionParams
	{
		[FieldOffset(0)]
		public nint pointerEventData;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetClickThresholdWithInputKeyType_FunctionParams
	{
		[FieldOffset(0)]
		public byte inputKeyType;
	}

	private FLGUIDelegateHandleWrapper? HandleWrapper;

	private static ELGUIPointerInputType InputType;

	private Action<EOperationType, EOperationType> ShowTypeChange;

	private Action<bool, int, int> ControllerConnectChange;

	private readonly float TouchClickThreshold = 10f;

	private readonly float MouseClickThreshold = 5f;

	private readonly float GamepadClickThreshold = 5f;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Ui/LguiEventSystem/TsLguiEventSystemActor.TsLguiEventSystemActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_StandaloneInputModule;

	private static int __PropertyOffset_TouchInputModule;

	private static int __PropertyOffset_NavigationEnable;

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe ULGUI_StandaloneInputModule? StandaloneInputModule
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUI_StandaloneInputModule>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StandaloneInputModule));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StandaloneInputModule), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe ULGUI_TouchInputModule? TouchInputModule
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUI_TouchInputModule>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TouchInputModule));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TouchInputModule), (IUnrealUObject)(object)value);
		}
	}

	private ULGUI_PointerInputModule? CurrentInputModule { get; set; }

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool NavigationEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationEnable) = value;
		}
	}

	internal (int Id, FVector2D Position)? DispatchingTouch { get; private set; }

	static TsLguiEventSystemActor()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void InitializeLguiEventSystemActor()
	{
		RefreshCurrentInputModule();
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		object handleWrapper;
		if (standaloneInputModule == null)
		{
			handleWrapper = null;
		}
		else
		{
			FLGUIPointerInputChange_DynamicDelegate val = DelegateUtils.ToManualReleaseDelegate<FLGUIPointerInputChange_DynamicDelegate>((Delegate)new Action<ELGUIPointerInputType>(ChangeController));
			handleWrapper = ((ULGUI_PointerInputModule)standaloneInputModule).RegisterInputChangeEvent(ref val);
		}
		HandleWrapper = (FLGUIDelegateHandleWrapper?)handleWrapper;
		AddEvents();
		RegisterControllerChange();
		CursorController.Instance.SetWindowCursorStyle();
		RegisterPointEnterExitEvent();
		BroadCastInputType();
	}

	public void ResetLguiEventSystemActor()
	{
		if (HandleWrapper != null)
		{
			ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
			if (standaloneInputModule != null)
			{
				((ULGUI_PointerInputModule)standaloneInputModule).UnregisterInputChangeEvent(HandleWrapper);
			}
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<ELGUIPointerInputType>(ChangeController));
		HandleWrapper = null;
		UnRegisterControllerChange();
		RemoveEvents();
		UnRegisterPointEnterExitEvent();
	}

	private void AddEvents()
	{
		ShowTypeChange = (EOperationType last, EOperationType now) =>
		{
			RefreshCurrentInputModule();
		};
		EventSystem.Instance.Add(EEventName.ShowTypeChange, ShowTypeChange);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ShowTypeChange, ShowTypeChange);
	}

	private void RegisterControllerChange()
	{
		ControllerConnectChange = (bool bIsConnected, int platformUserId, int controllerId) =>
		{
			EventSystem.Instance.Emit(EEventName.ControllerConnectChange, bIsConnected, platformUserId, controllerId);
		};
		ULGUIEventSystem eventSystem = ((ALGUIEventSystemActor)this).EventSystem;
		if (eventSystem != null)
		{
			eventSystem.OnConnectionChanged.Add(ControllerConnectChange);
		}
	}

	private void UnRegisterControllerChange()
	{
		ULGUIEventSystem eventSystem = ((ALGUIEventSystemActor)this).EventSystem;
		if (eventSystem != null)
		{
			eventSystem.OnConnectionChanged.Remove(ControllerConnectChange);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void InputTrigger(bool triggerPress, EMouseButtonType mouseButtonType)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected I4, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLguiEventSystemActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InputTrigger"), StaticClass(), ref num, ref num2))
		{
			InputTrigger_Implementation(triggerPress, mouseButtonType);
			return;
		}
		__InputTrigger_FunctionParams* ptr = (__InputTrigger_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->triggerPress = triggerPress;
		ptr->mouseButtonType = (byte)(int)mouseButtonType;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void InputTrigger_Implementation(bool triggerPress, EMouseButtonType mouseButtonType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInTouch())
		{
			return;
		}
		APlayerController playerController = Global.PlayerController;
		if (playerController != null && playerController.bShowMouseCursor)
		{
			ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
			if (standaloneInputModule != null)
			{
				standaloneInputModule.InputTrigger(triggerPress, mouseButtonType);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void InputNavigation(ELGUINavigationDirection direction, bool pressOrRelease, bool forceNavigation = false)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected I4, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLguiEventSystemActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InputNavigation"), StaticClass(), ref num, ref num2))
		{
			InputNavigation_Implementation(direction, pressOrRelease, forceNavigation);
			return;
		}
		__InputNavigation_FunctionParams* ptr = (__InputNavigation_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->direction = (byte)(int)direction;
		ptr->pressOrRelease = pressOrRelease;
		ptr->forceNavigation = forceNavigation;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void InputNavigation_Implementation(ELGUINavigationDirection direction, bool pressOrRelease, bool forceNavigation = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if ((NavigationEnable || forceNavigation) && CurrentInputModule != null)
		{
			InputType = (ELGUIPointerInputType)1;
			CurrentInputModule.InputNavigation(direction, pressOrRelease);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void InputTriggerForNavigation(bool triggerPress)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLguiEventSystemActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InputTriggerForNavigation"), StaticClass(), ref num, ref num2))
		{
			InputTriggerForNavigation_Implementation(triggerPress);
			return;
		}
		__InputTriggerForNavigation_FunctionParams* ptr = (__InputTriggerForNavigation_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->triggerPress = triggerPress;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void InputTriggerForNavigation_Implementation(bool triggerPress)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentInputModule != null)
		{
			InputType = (ELGUIPointerInputType)1;
			CurrentInputModule.InputTriggerForNavigation(triggerPress);
		}
	}

	public void SwitchToNavigationInputType()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentInputModule != null && (int)InputType != 1)
		{
			InputType = (ELGUIPointerInputType)1;
			CurrentInputModule.SwitchToNavigationInputType();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void InputScroll(float axisValue)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLguiEventSystemActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InputScroll"), StaticClass(), ref num, ref num2))
		{
			InputScroll_Implementation(axisValue);
			return;
		}
		__InputScroll_FunctionParams* ptr = (__InputScroll_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->axisValue = axisValue;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void InputScroll_Implementation(float axisValue)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		if (standaloneInputModule != null)
		{
			standaloneInputModule.InputScroll(ref axisValue);
		}
		if (!Info.Instance.IsInTouch() && axisValue != 0f)
		{
			ULGUIPointerEventData pointerEventData = GetPointerEventData(0f, createIfNotExist: true);
			if (pointerEventData != null && (int)pointerEventData.inputType != 0)
			{
				pointerEventData.inputType = (ELGUIPointerInputType)0;
				ChangeController(pointerEventData.inputType);
			}
		}
	}

	public void InputScrollByGamepad(float axisValue)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		if (standaloneInputModule != null)
		{
			standaloneInputModule.InputScroll(ref axisValue);
		}
		if (axisValue != 0f)
		{
			ULGUIPointerEventData pointerEventData = GetPointerEventData(0f, createIfNotExist: true);
			if (pointerEventData != null && (int)pointerEventData.inputType != 1)
			{
				pointerEventData.inputType = (ELGUIPointerInputType)1;
				ChangeController(pointerEventData.inputType);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void InputTouchTrigger(bool touchPress, int touchId, FVector touchPointPosition)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLguiEventSystemActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InputTouchTrigger"), StaticClass(), ref num, ref num2))
		{
			InputTouchTrigger_Implementation(touchPress, touchId, touchPointPosition);
			return;
		}
		__InputTouchTrigger_FunctionParams* ptr = (__InputTouchTrigger_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->touchPress = touchPress;
		ptr->touchId = touchId;
		Unsafe.Write(&ptr->touchPointPosition, touchPointPosition);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void InputTouchTrigger_Implementation(bool touchPress, int touchId, FVector touchPointPosition)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int num = touchId;
		if (Info.Instance.IsMobileInputModel() && Info.Instance.IsInGamepad())
		{
			num = touchId + 1000;
		}
		(int, FVector2D)? dispatchingTouch = DispatchingTouch;
		DispatchingTouch = (num, new FVector2D(touchPointPosition.X, touchPointPosition.Y));
		try
		{
			ULGUI_TouchInputModule? touchInputModule = TouchInputModule;
			if (touchInputModule != null)
			{
				touchInputModule.InputTouchTrigger(touchPress, num, ref touchPointPosition);
			}
		}
		finally
		{
			DispatchingTouch = dispatchingTouch;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void InputTouchMove(int touchId, FVector touchPointPosition)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLguiEventSystemActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InputTouchMove"), StaticClass(), ref num, ref num2))
		{
			InputTouchMove_Implementation(touchId, touchPointPosition);
			return;
		}
		__InputTouchMove_FunctionParams* ptr = (__InputTouchMove_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->touchId = touchId;
		Unsafe.Write(&ptr->touchPointPosition, touchPointPosition);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void InputTouchMove_Implementation(int touchId, FVector touchPointPosition)
	{
		int num = touchId;
		if (Info.Instance.IsMobileInputModel() && Info.Instance.IsInGamepad())
		{
			num = touchId + 1000;
			ULGUI_TouchInputModule? touchInputModule = TouchInputModule;
			if (touchInputModule != null)
			{
				touchInputModule.InputTouchMoved(num, ref touchPointPosition);
			}
			ULGUI_TouchInputModule? touchInputModule2 = TouchInputModule;
			if (touchInputModule2 != null)
			{
				touchInputModule2.RefreshProcessInput();
			}
		}
		else
		{
			ULGUI_TouchInputModule? touchInputModule3 = TouchInputModule;
			if (touchInputModule3 != null)
			{
				touchInputModule3.InputTouchMoved(num, ref touchPointPosition);
			}
		}
	}

	public void RefreshCurrentInputModule()
	{
		if (Info.Instance.IsInTouch())
		{
			CurrentInputModule = (ULGUI_PointerInputModule?)(object)TouchInputModule;
		}
		else
		{
			CurrentInputModule = (ULGUI_PointerInputModule?)(object)StandaloneInputModule;
		}
		ULGUI_PointerInputModule? currentInputModule = CurrentInputModule;
		if (currentInputModule != null)
		{
			((UActorComponent)currentInputModule).Activate(false);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual UUIItem? GetNowHitComponent()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLguiEventSystemActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNowHitComponent"), StaticClass(), ref num, ref num2))
		{
			return GetNowHitComponent_Implementation();
		}
		__GetNowHitComponent_FunctionParams* ptr = (__GetNowHitComponent_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UUIItem orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return orCreateUObjectByNativePointer;
	}

	protected UUIItem? GetNowHitComponent_Implementation()
	{
		ULGUI_PointerInputModule? currentInputModule = CurrentInputModule;
		if (currentInputModule == null)
		{
			return null;
		}
		return currentInputModule.GetNowHitComponent();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual ULGUIPointerEventData? GetPointerEventData(float pointerId, bool createIfNotExist = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLguiEventSystemActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetPointerEventData"), StaticClass(), ref num, ref num2))
		{
			return GetPointerEventData_Implementation(pointerId, createIfNotExist);
		}
		__GetPointerEventData_FunctionParams* ptr = (__GetPointerEventData_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->pointerId = pointerId;
		ptr->createIfNotExist = createIfNotExist;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		ULGUIPointerEventData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return orCreateUObjectByNativePointer;
	}

	protected ULGUIPointerEventData? GetPointerEventData_Implementation(float pointerId, bool createIfNotExist = false)
	{
		ULGUI_PointerInputModule? currentInputModule = CurrentInputModule;
		if (currentInputModule == null)
		{
			return null;
		}
		return currentInputModule.GetPointerEventData((int)pointerId, createIfNotExist);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool IsPointerEventDataLineTrace(ULGUIPointerEventData pointerEventData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLguiEventSystemActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("IsPointerEventDataLineTrace"), StaticClass(), ref num, ref num2))
		{
			return IsPointerEventDataLineTrace_Implementation(pointerEventData);
		}
		__IsPointerEventDataLineTrace_FunctionParams* ptr = (__IsPointerEventDataLineTrace_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->pointerEventData = ((pointerEventData != null) ? ((UnrealObject)pointerEventData).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool IsPointerEventDataLineTrace_Implementation(ULGUIPointerEventData pointerEventData)
	{
		if (CurrentInputModule != null)
		{
			return !CurrentInputModule.IsPointerEventDataLineTrace(pointerEventData);
		}
		return false;
	}

	public bool SimulateClickButton(int pointerId, UUIItem uiItem, Nullable pivot)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		pivot = pivot ?? new FVector2D(0.5f, 0.5f);
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		if (standaloneInputModule == null)
		{
			return false;
		}
		return standaloneInputModule.SimulationLineTrace(pointerId, uiItem, ref pivot);
	}

	public bool SimulationPointerDownUp(int pointerId, UUIItem uiItem, bool isPress, FVector2D pivot)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		if (standaloneInputModule == null)
		{
			return false;
		}
		bool flag = isPress;
		Nullable val = pivot;
		return standaloneInputModule.SimulationPointerDownUp(pointerId, uiItem, flag, ref val);
	}

	public void SimulationPointerTrigger(int pointerId, bool isPress)
	{
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		if (standaloneInputModule != null)
		{
			standaloneInputModule.SimulationPointerTrigger(pointerId, isPress);
		}
	}

	public void ResetNowIsTriggerPressed(int pointerId)
	{
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		if (standaloneInputModule != null)
		{
			standaloneInputModule.ResetNowIsTriggerPressed(pointerId);
		}
	}

	public void UpdateNavigationListener(USceneComponent? component)
	{
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		if (standaloneInputModule != null)
		{
			((ULGUI_PointerInputModule)standaloneInputModule).UpdateNavigation(component);
		}
	}

	public void SetIsUseMouse(bool value)
	{
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		if (standaloneInputModule != null)
		{
			standaloneInputModule.SetIsForceChange(value);
		}
	}

	public void SetIsForceChange(bool value)
	{
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		if (standaloneInputModule != null)
		{
			standaloneInputModule.SetIsForceChange(value);
		}
	}

	public void SetPrevMousePosition(float x, float y)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ULGUIPointerEventData pointerEventData = GetPointerEventData(0f, createIfNotExist: true);
		if (pointerEventData != null)
		{
			pointerEventData.prevMousePos = new FVector2D(x, y);
		}
	}

	public void SetCurrentInputKeyType(EInputKeyType inputKeyType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInTouch())
		{
			ULGUI_TouchInputModule? touchInputModule = TouchInputModule;
			if (touchInputModule != null)
			{
				((ULGUI_PointerInputModule)touchInputModule).SetCurrentInputKeyType(inputKeyType);
			}
		}
		else
		{
			ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
			if (standaloneInputModule != null)
			{
				((ULGUI_PointerInputModule)standaloneInputModule).SetCurrentInputKeyType(inputKeyType);
			}
		}
		SetClickThresholdWithInputKeyType(inputKeyType);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void SetClickThresholdWithInputKeyType(EInputKeyType inputKeyType)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected I4, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsLguiEventSystemActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetClickThresholdWithInputKeyType"), StaticClass(), ref num, ref num2))
		{
			SetClickThresholdWithInputKeyType_Implementation(inputKeyType);
			return;
		}
		__SetClickThresholdWithInputKeyType_FunctionParams* ptr = (__SetClickThresholdWithInputKeyType_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->inputKeyType = (byte)(int)inputKeyType;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetClickThresholdWithInputKeyType_Implementation(EInputKeyType inputKeyType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected I4, but got Unknown
		if (StandaloneInputModule != null)
		{
			switch (inputKeyType - 1)
			{
			case 0:
				((ULGUI_PointerInputModule)StandaloneInputModule).SetClickThreshold(MouseClickThreshold);
				break;
			case 2:
				((ULGUI_PointerInputModule)StandaloneInputModule).SetClickThreshold(TouchClickThreshold);
				break;
			case 1:
				((ULGUI_PointerInputModule)StandaloneInputModule).SetClickThreshold(GamepadClickThreshold);
				break;
			}
		}
	}

	public void OverrideMousePosition(FVector2D vector2D)
	{
		ULGUI_StandaloneInputModule? standaloneInputModule = StandaloneInputModule;
		if (standaloneInputModule != null)
		{
			standaloneInputModule.InputOverrideMousePosition(ref vector2D);
		}
	}

	public void SetIsOverrideMousePosition(bool value)
	{
		if (StandaloneInputModule != null)
		{
			StandaloneInputModule.bOverrideMousePosition = value;
		}
	}

	public bool IsInPointerInputType()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)InputType == 0;
	}

	public bool IsInNavigationInputType()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)InputType == 1;
	}

	private void RegisterPointEnterExitEvent()
	{
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			ULGUIEventSystem eventSystem = ((ALGUIEventSystemActor)this).EventSystem;
			if (eventSystem != null)
			{
				FLGUIPointerEnterExit_DynamicDelegate val = DelegateUtils.ToManualReleaseDelegate<FLGUIPointerEnterExit_DynamicDelegate>((Delegate)new Action<bool>(CursorController.Instance.CursorEnterExit));
				eventSystem.RegisterPointerEnterExitEvent(ref val);
			}
		}
	}

	private void UnRegisterPointEnterExitEvent()
	{
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			ULGUIEventSystem eventSystem = ((ALGUIEventSystemActor)this).EventSystem;
			if (eventSystem != null)
			{
				eventSystem.UnRegisterPointerEnterExitEvent();
			}
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool>(CursorController.Instance.CursorEnterExit));
		}
	}

	private void BroadCastInputType()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		InputType = ((ALGUIEventSystemActor)this).EventSystem.defaultInputType;
		EventSystem.Instance.Emit<ELGUIPointerInputType>(EEventName.PointerInputTypeChange, ((ALGUIEventSystemActor)this).EventSystem.defaultInputType);
	}

	private static void ChangeController(ELGUIPointerInputType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		InputType = type;
		if ((int)type == 0)
		{
			Info.Instance.SwitchInputControllerType((EInputControllerType)1, "MouseMove");
		}
		EventSystem.Instance.Emit<ELGUIPointerInputType>(EEventName.PointerInputTypeChange, type);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		InputType = (ELGUIPointerInputType)2;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Ui/LguiEventSystem/TsLguiEventSystemActor.TsLguiEventSystemActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsLguiEventSystemActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsLguiEventSystemActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsLguiEventSystemActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_InputTrigger_Implementation(__InputTrigger_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		EMouseButtonType mouseButtonType = (EMouseButtonType)__Params->mouseButtonType;
		InputTrigger_Implementation(__Params->triggerPress, mouseButtonType);
	}

	protected unsafe virtual void __CPPCALL_InputNavigation_Implementation(__InputNavigation_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ELGUINavigationDirection direction = (ELGUINavigationDirection)__Params->direction;
		InputNavigation_Implementation(direction, __Params->pressOrRelease, __Params->forceNavigation);
	}

	protected unsafe virtual void __CPPCALL_InputTriggerForNavigation_Implementation(__InputTriggerForNavigation_FunctionParams* __Params)
	{
		InputTriggerForNavigation_Implementation(__Params->triggerPress);
	}

	protected unsafe virtual void __CPPCALL_InputScroll_Implementation(__InputScroll_FunctionParams* __Params)
	{
		InputScroll_Implementation(__Params->axisValue);
	}

	protected unsafe virtual void __CPPCALL_InputTouchTrigger_Implementation(__InputTouchTrigger_FunctionParams* __Params)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		InputTouchTrigger_Implementation(__Params->touchPress, __Params->touchId, __Params->touchPointPosition);
	}

	protected unsafe virtual void __CPPCALL_InputTouchMove_Implementation(__InputTouchMove_FunctionParams* __Params)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		InputTouchMove_Implementation(__Params->touchId, __Params->touchPointPosition);
	}

	protected unsafe virtual void __CPPCALL_GetNowHitComponent_Implementation(__GetNowHitComponent_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UUIItem? nowHitComponent_Implementation = GetNowHitComponent_Implementation();
		*num = ((nowHitComponent_Implementation != null) ? ((UnrealObject)nowHitComponent_Implementation).NativePtr : 0);
	}

	protected unsafe virtual void __CPPCALL_GetPointerEventData_Implementation(__GetPointerEventData_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		ULGUIPointerEventData? pointerEventData_Implementation = GetPointerEventData_Implementation(__Params->pointerId, __Params->createIfNotExist);
		*num = ((pointerEventData_Implementation != null) ? ((UnrealObject)pointerEventData_Implementation).NativePtr : 0);
	}

	protected unsafe virtual void __CPPCALL_IsPointerEventDataLineTrace_Implementation(__IsPointerEventDataLineTrace_FunctionParams* __Params)
	{
		ULGUIPointerEventData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(__Params->pointerEventData);
		__Params->__Result = IsPointerEventDataLineTrace_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_SetClickThresholdWithInputKeyType_Implementation(__SetClickThresholdWithInputKeyType_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		EInputKeyType clickThresholdWithInputKeyType_Implementation = (EInputKeyType)__Params->inputKeyType;
		SetClickThresholdWithInputKeyType_Implementation(clickThresholdWithInputKeyType_Implementation);
	}
}
