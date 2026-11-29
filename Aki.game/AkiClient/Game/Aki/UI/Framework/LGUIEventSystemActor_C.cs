using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Framework;

[UnrealObjectPath("/Game/Aki/UI/Framework/LGUIEventSystemActor.LGUIEventSystemActor_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class LGUIEventSystemActor_C : ALGUIEventSystemActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_27_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_26_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Down_K2Node_InputKeyEvent_25_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Down_K2Node_InputKeyEvent_24_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Up_K2Node_InputKeyEvent_23_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Up_K2Node_InputKeyEvent_22_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Right_K2Node_InputKeyEvent_21_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Right_K2Node_InputKeyEvent_20_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Left_K2Node_InputKeyEvent_19_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Left_K2Node_InputKeyEvent_18_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Enter_K2Node_InputKeyEvent_17_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Enter_K2Node_InputKeyEvent_16_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InpTchEvt_Moved_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;

		[FieldOffset(4)]
		public FVector Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InpTchEvt_Released_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;

		[FieldOffset(4)]
		public FVector Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InpTchEvt_Pressed_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;

		[FieldOffset(4)]
		public FVector Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_15_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_14_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_13_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_12_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_11_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_10_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_9_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_8_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_7_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_6_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_RightMouseButton_K2Node_InputKeyEvent_5_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_RightMouseButton_K2Node_InputKeyEvent_4_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_3_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_2_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_AnyKey_K2Node_InputKeyEvent_1_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_AnyKey_K2Node_InputKeyEvent_0_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InpAxisKeyEvt_MouseWheelAxis_K2Node_InputAxisKeyEvent_0_FunctionParams
	{
		[FieldOffset(0)]
		public float AxisValue;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Framework/LGUIEventSystemActor.LGUIEventSystemActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnClickKey__DelegateSignature_NativeFunctionPtr;

	public static nint __OnTouchMove__DelegateSignature_NativeFunctionPtr;

	public static nint __OnTouch__DelegateSignature_NativeFunctionPtr;

	public static nint __OnMiddleMouseScroll__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_LGUI_TouchInputModule;

	internal static int __PropertyOffset_LGUI_StandaloneInputModule;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_ValidInputModule;

	internal static int __PropertyOffset_OnMiddleMouseScroll;

	private OnMiddleMouseScroll? _OnMiddleMouseScroll;

	internal static int __PropertyOffset_OnTouch;

	private OnTouch? _OnTouch;

	internal static int __PropertyOffset_OnTouchMove;

	private OnTouchMove? _OnTouchMove;

	internal static int __PropertyOffset_OnClickKey;

	private OnClickKey? _OnClickKey;

	private static nint __InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_27_NativeFunctionPtr;

	private static nint __InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_26_NativeFunctionPtr;

	private static nint __InpActEvt_Down_K2Node_InputKeyEvent_25_NativeFunctionPtr;

	private static nint __InpActEvt_Down_K2Node_InputKeyEvent_24_NativeFunctionPtr;

	private static nint __InpActEvt_Up_K2Node_InputKeyEvent_23_NativeFunctionPtr;

	private static nint __InpActEvt_Up_K2Node_InputKeyEvent_22_NativeFunctionPtr;

	private static nint __InpActEvt_Right_K2Node_InputKeyEvent_21_NativeFunctionPtr;

	private static nint __InpActEvt_Right_K2Node_InputKeyEvent_20_NativeFunctionPtr;

	private static nint __InpActEvt_Left_K2Node_InputKeyEvent_19_NativeFunctionPtr;

	private static nint __InpActEvt_Left_K2Node_InputKeyEvent_18_NativeFunctionPtr;

	private static nint __InpActEvt_Enter_K2Node_InputKeyEvent_17_NativeFunctionPtr;

	private static nint __InpActEvt_Enter_K2Node_InputKeyEvent_16_NativeFunctionPtr;

	private static nint __InpTchEvt_Moved_NativeFunctionPtr;

	private static nint __InpTchEvt_Released_NativeFunctionPtr;

	private static nint __InpTchEvt_Pressed_NativeFunctionPtr;

	private static nint __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_15_NativeFunctionPtr;

	private static nint __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_14_NativeFunctionPtr;

	private static nint __InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_13_NativeFunctionPtr;

	private static nint __InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_12_NativeFunctionPtr;

	private static nint __InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_11_NativeFunctionPtr;

	private static nint __InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_10_NativeFunctionPtr;

	private static nint __InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_9_NativeFunctionPtr;

	private static nint __InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_8_NativeFunctionPtr;

	private static nint __InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_7_NativeFunctionPtr;

	private static nint __InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_6_NativeFunctionPtr;

	private static nint __InpActEvt_RightMouseButton_K2Node_InputKeyEvent_5_NativeFunctionPtr;

	private static nint __InpActEvt_RightMouseButton_K2Node_InputKeyEvent_4_NativeFunctionPtr;

	private static nint __InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_3_NativeFunctionPtr;

	private static nint __InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_2_NativeFunctionPtr;

	private static nint __InpActEvt_AnyKey_K2Node_InputKeyEvent_1_NativeFunctionPtr;

	private static nint __InpActEvt_AnyKey_K2Node_InputKeyEvent_0_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __InpAxisKeyEvt_MouseWheelAxis_K2Node_InputAxisKeyEvent_0_NativeFunctionPtr;

	public unsafe ULGUI_TouchInputModule? LGUI_TouchInputModule
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUI_TouchInputModule>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LGUI_TouchInputModule));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LGUI_TouchInputModule), (IUnrealUObject)(object)value);
		}
	}

	public unsafe ULGUI_StandaloneInputModule? LGUI_StandaloneInputModule
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUI_StandaloneInputModule>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LGUI_StandaloneInputModule));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LGUI_StandaloneInputModule), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe ULGUI_PointerInputModule? ValidInputModule
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUI_PointerInputModule>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ValidInputModule));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ValidInputModule), (IUnrealUObject)(object)value);
		}
	}

	public OnMiddleMouseScroll OnMiddleMouseScroll
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnMiddleMouseScroll ?? (_OnMiddleMouseScroll = new OnMiddleMouseScroll(((UnrealObject)this).NativePtr + __PropertyOffset_OnMiddleMouseScroll, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnMiddleMouseScroll, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnTouch OnTouch
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnTouch ?? (_OnTouch = new OnTouch(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouch, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouch, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnTouchMove OnTouchMove
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnTouchMove ?? (_OnTouchMove = new OnTouchMove(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouchMove, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouchMove, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnClickKey OnClickKey
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnClickKey ?? (_OnClickKey = new OnClickKey(((UnrealObject)this).NativePtr + __PropertyOffset_OnClickKey, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnClickKey, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/UI/Framework/LGUIEventSystemActor.LGUIEventSystemActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LGUIEventSystemActor_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LGUIEventSystemActor_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_27(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_27_FunctionParams* ptr = (__InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_27_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_27_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_27_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_27_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_26(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_26_FunctionParams* ptr = (__InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_26_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_26_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_26_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_FaceButton_Bottom_K2Node_InputKeyEvent_26_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Down_K2Node_InputKeyEvent_25(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Down_K2Node_InputKeyEvent_25_FunctionParams* ptr = (__InpActEvt_Down_K2Node_InputKeyEvent_25_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Down_K2Node_InputKeyEvent_25_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Down_K2Node_InputKeyEvent_25_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Down_K2Node_InputKeyEvent_25_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Down_K2Node_InputKeyEvent_24(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Down_K2Node_InputKeyEvent_24_FunctionParams* ptr = (__InpActEvt_Down_K2Node_InputKeyEvent_24_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Down_K2Node_InputKeyEvent_24_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Down_K2Node_InputKeyEvent_24_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Down_K2Node_InputKeyEvent_24_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Up_K2Node_InputKeyEvent_23(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Up_K2Node_InputKeyEvent_23_FunctionParams* ptr = (__InpActEvt_Up_K2Node_InputKeyEvent_23_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Up_K2Node_InputKeyEvent_23_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Up_K2Node_InputKeyEvent_23_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Up_K2Node_InputKeyEvent_23_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Up_K2Node_InputKeyEvent_22(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Up_K2Node_InputKeyEvent_22_FunctionParams* ptr = (__InpActEvt_Up_K2Node_InputKeyEvent_22_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Up_K2Node_InputKeyEvent_22_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Up_K2Node_InputKeyEvent_22_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Up_K2Node_InputKeyEvent_22_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Right_K2Node_InputKeyEvent_21(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Right_K2Node_InputKeyEvent_21_FunctionParams* ptr = (__InpActEvt_Right_K2Node_InputKeyEvent_21_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Right_K2Node_InputKeyEvent_21_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Right_K2Node_InputKeyEvent_21_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Right_K2Node_InputKeyEvent_21_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Right_K2Node_InputKeyEvent_20(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Right_K2Node_InputKeyEvent_20_FunctionParams* ptr = (__InpActEvt_Right_K2Node_InputKeyEvent_20_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Right_K2Node_InputKeyEvent_20_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Right_K2Node_InputKeyEvent_20_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Right_K2Node_InputKeyEvent_20_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Left_K2Node_InputKeyEvent_19(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Left_K2Node_InputKeyEvent_19_FunctionParams* ptr = (__InpActEvt_Left_K2Node_InputKeyEvent_19_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Left_K2Node_InputKeyEvent_19_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Left_K2Node_InputKeyEvent_19_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Left_K2Node_InputKeyEvent_19_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Left_K2Node_InputKeyEvent_18(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Left_K2Node_InputKeyEvent_18_FunctionParams* ptr = (__InpActEvt_Left_K2Node_InputKeyEvent_18_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Left_K2Node_InputKeyEvent_18_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Left_K2Node_InputKeyEvent_18_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Left_K2Node_InputKeyEvent_18_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Enter_K2Node_InputKeyEvent_17(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Enter_K2Node_InputKeyEvent_17_FunctionParams* ptr = (__InpActEvt_Enter_K2Node_InputKeyEvent_17_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Enter_K2Node_InputKeyEvent_17_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Enter_K2Node_InputKeyEvent_17_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Enter_K2Node_InputKeyEvent_17_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Enter_K2Node_InputKeyEvent_16(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Enter_K2Node_InputKeyEvent_16_FunctionParams* ptr = (__InpActEvt_Enter_K2Node_InputKeyEvent_16_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Enter_K2Node_InputKeyEvent_16_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Enter_K2Node_InputKeyEvent_16_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Enter_K2Node_InputKeyEvent_16_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpTchEvt_Moved(ETouchIndex FingerIndex, FVector Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__InpTchEvt_Moved_FunctionParams* ptr = (__InpTchEvt_Moved_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpTchEvt_Moved_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->FingerIndex, TEnumAsByte<ETouchIndex>.op_Implicit(FingerIndex));
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpTchEvt_Moved_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpTchEvt_Released(ETouchIndex FingerIndex, FVector Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__InpTchEvt_Released_FunctionParams* ptr = (__InpTchEvt_Released_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpTchEvt_Released_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->FingerIndex, TEnumAsByte<ETouchIndex>.op_Implicit(FingerIndex));
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpTchEvt_Released_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpTchEvt_Pressed(ETouchIndex FingerIndex, FVector Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__InpTchEvt_Pressed_FunctionParams* ptr = (__InpTchEvt_Pressed_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpTchEvt_Pressed_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->FingerIndex, TEnumAsByte<ETouchIndex>.op_Implicit(FingerIndex));
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpTchEvt_Pressed_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_15(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_15_FunctionParams* ptr = (__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_15_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_15_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_15_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_15_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_14(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_14_FunctionParams* ptr = (__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_14_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_14_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_14_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_14_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_13(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_13_FunctionParams* ptr = (__InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_13_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_13_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_13_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_13_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_12(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_12_FunctionParams* ptr = (__InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_12_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_12_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_12_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Left_K2Node_InputKeyEvent_12_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_11(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_11_FunctionParams* ptr = (__InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_11_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_11_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_11_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_11_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_10(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_10_FunctionParams* ptr = (__InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_10_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_10_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_10_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Right_K2Node_InputKeyEvent_10_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_9(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_9_FunctionParams* ptr = (__InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_9_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_9_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_9_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_9_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_8(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_8_FunctionParams* ptr = (__InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_8_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_8_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_8_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Up_K2Node_InputKeyEvent_8_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_7(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_7_FunctionParams* ptr = (__InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_7_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_7_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_7_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_7_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_6(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_6_FunctionParams* ptr = (__InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_6_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_6_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_6_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_Gamepad_LeftStick_Down_K2Node_InputKeyEvent_6_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_RightMouseButton_K2Node_InputKeyEvent_5(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_RightMouseButton_K2Node_InputKeyEvent_5_FunctionParams* ptr = (__InpActEvt_RightMouseButton_K2Node_InputKeyEvent_5_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_RightMouseButton_K2Node_InputKeyEvent_5_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_RightMouseButton_K2Node_InputKeyEvent_5_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_RightMouseButton_K2Node_InputKeyEvent_5_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_RightMouseButton_K2Node_InputKeyEvent_4(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_RightMouseButton_K2Node_InputKeyEvent_4_FunctionParams* ptr = (__InpActEvt_RightMouseButton_K2Node_InputKeyEvent_4_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_RightMouseButton_K2Node_InputKeyEvent_4_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_RightMouseButton_K2Node_InputKeyEvent_4_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_RightMouseButton_K2Node_InputKeyEvent_4_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_3(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_3_FunctionParams* ptr = (__InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_3_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_3_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_3_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_3_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_2(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_2_FunctionParams* ptr = (__InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_2_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_2_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_2_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_MiddleMouseButton_K2Node_InputKeyEvent_2_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_AnyKey_K2Node_InputKeyEvent_1(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_AnyKey_K2Node_InputKeyEvent_1_FunctionParams* ptr = (__InpActEvt_AnyKey_K2Node_InputKeyEvent_1_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_AnyKey_K2Node_InputKeyEvent_1_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_AnyKey_K2Node_InputKeyEvent_1_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_AnyKey_K2Node_InputKeyEvent_1_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_AnyKey_K2Node_InputKeyEvent_0(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_AnyKey_K2Node_InputKeyEvent_0_FunctionParams* ptr = (__InpActEvt_AnyKey_K2Node_InputKeyEvent_0_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_AnyKey_K2Node_InputKeyEvent_0_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_AnyKey_K2Node_InputKeyEvent_0_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_AnyKey_K2Node_InputKeyEvent_0_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpAxisKeyEvt_MouseWheelAxis_K2Node_InputAxisKeyEvent_0(float AxisValue)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InpAxisKeyEvt_MouseWheelAxis_K2Node_InputAxisKeyEvent_0_FunctionParams* ptr = (__InpAxisKeyEvt_MouseWheelAxis_K2Node_InputAxisKeyEvent_0_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpAxisKeyEvt_MouseWheelAxis_K2Node_InputAxisKeyEvent_0_NativeFunctionPtr), (void*)ptr, 1);
		ptr->AxisValue = AxisValue;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpAxisKeyEvt_MouseWheelAxis_K2Node_InputAxisKeyEvent_0_NativeFunctionPtr, (void*)ptr);
	}

	protected LGUIEventSystemActor_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
