using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.HotPatch;

[UnrealObjectPath("/Game/Aki/HotPatch/TsHotFixActionHandle.TsHotFixActionHandle_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class TsHotFixActionHandle_C : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnAnyKeyPressAction_FunctionParams
	{
		[FieldOffset(0)]
		public byte key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ClearKeyBinding_FunctionParams
	{
		[FieldOffset(0)]
		public nint controller;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __AddAnyKeyPress_FunctionParams
	{
		[FieldOffset(0)]
		public nint controller;

		[FieldOffset(8)]
		public byte chord;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ClearAxisBinding_FunctionParams
	{
		[FieldOffset(0)]
		public nint controller;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __OnAxisInput_FunctionParams
	{
		[FieldOffset(0)]
		public float value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddAxisBinding_FunctionParams
	{
		[FieldOffset(0)]
		public FString axisName;

		[FieldOffset(16)]
		public nint controller;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddTouchMoveBinding_FunctionParams
	{
		[FieldOffset(0)]
		public nint controller;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnTouchMoveAction_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> touchindex;

		[FieldOffset(4)]
		public FVector position;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ClearActionBinding_FunctionParams
	{
		[FieldOffset(0)]
		public nint controller;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnTouchReleaseAction_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> touchIndex;

		[FieldOffset(4)]
		public FVector position;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnTouchPressAction_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> touchIndex;

		[FieldOffset(4)]
		public FVector position;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddTouchReleaseBinding_FunctionParams
	{
		[FieldOffset(0)]
		public nint controller;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddTouchPressBinding_FunctionParams
	{
		[FieldOffset(0)]
		public nint controller;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddReleaseBinding_FunctionParams
	{
		[FieldOffset(0)]
		public FString actionName;

		[FieldOffset(16)]
		public nint controller;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddPressBinding_FunctionParams
	{
		[FieldOffset(0)]
		public FString actionName;

		[FieldOffset(16)]
		public nint controller;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnReleaseAction_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnPressAction_FunctionParams
	{
		[FieldOffset(0)]
		public byte key;
	}

	public const string __ObjectPath = "/Game/Aki/HotPatch/TsHotFixActionHandle.TsHotFixActionHandle_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnAnyKeyPressCallback__DelegateSignature_NativeFunctionPtr;

	public static nint __OnAxisCallback__DelegateSignature_NativeFunctionPtr;

	public static nint __OnTouchMovedActionCallback__DelegateSignature_NativeFunctionPtr;

	public static nint __OnTouchActionCallback__DelegateSignature_NativeFunctionPtr;

	public static nint __OnPressActionCallback__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_FuncName;

	internal static int __PropertyOffset_目标;

	internal static int __PropertyOffset_ActionName;

	internal static int __PropertyOffset_bPress;

	internal static int __PropertyOffset_OnPressActionCallback;

	private OnPressActionCallback? _OnPressActionCallback;

	internal static int __PropertyOffset_TouchIndex;

	internal static int __PropertyOffset_TouchPosition;

	internal static int __PropertyOffset_OnTouchActionCallback;

	private OnTouchActionCallback? _OnTouchActionCallback;

	internal static int __PropertyOffset_OnTouchMovedActionCallback;

	private OnTouchMovedActionCallback? _OnTouchMovedActionCallback;

	internal static int __PropertyOffset_OnAxisCallback;

	private OnAxisCallback? _OnAxisCallback;

	internal static int __PropertyOffset_AxisName;

	internal static int __PropertyOffset_Func_Name;

	internal static int __PropertyOffset_OnAnyKeyPressCallback;

	private OnAnyKeyPressCallback? _OnAnyKeyPressCallback;

	private static nint __OnAnyKeyPressAction_NativeFunctionPtr;

	private static nint __ClearKeyBinding_NativeFunctionPtr;

	private static nint __AddAnyKeyPress_NativeFunctionPtr;

	private static nint __ClearAxisBinding_NativeFunctionPtr;

	private static nint __OnAxisInput_NativeFunctionPtr;

	private static nint __AddAxisBinding_NativeFunctionPtr;

	private static nint __AddTouchMoveBinding_NativeFunctionPtr;

	private static nint __OnTouchMoveAction_NativeFunctionPtr;

	private static nint __ClearActionBinding_NativeFunctionPtr;

	private static nint __OnTouchReleaseAction_NativeFunctionPtr;

	private static nint __OnTouchPressAction_NativeFunctionPtr;

	private static nint __AddTouchReleaseBinding_NativeFunctionPtr;

	private static nint __AddTouchPressBinding_NativeFunctionPtr;

	private static nint __AddReleaseBinding_NativeFunctionPtr;

	private static nint __AddPressBinding_NativeFunctionPtr;

	private static nint __OnReleaseAction_NativeFunctionPtr;

	private static nint __OnPressAction_NativeFunctionPtr;

	public unsafe FName FuncName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FuncName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FuncName), value);
		}
	}

	public unsafe UObject? 目标
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_目标));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_目标), (IUnrealUObject)(object)value);
		}
	}

	public unsafe string ActionName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionName), value);
		}
	}

	public unsafe bool bPress
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPress);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPress) = value;
		}
	}

	public OnPressActionCallback OnPressActionCallback
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnPressActionCallback ?? (_OnPressActionCallback = new OnPressActionCallback(((UnrealObject)this).NativePtr + __PropertyOffset_OnPressActionCallback, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnPressActionCallback, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe TEnumAsByte<ETouchIndex> TouchIndex
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ETouchIndex>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TouchIndex));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TouchIndex), value);
		}
	}

	public unsafe FVector TouchPosition
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TouchPosition));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TouchPosition), value);
		}
	}

	public OnTouchActionCallback OnTouchActionCallback
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnTouchActionCallback ?? (_OnTouchActionCallback = new OnTouchActionCallback(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouchActionCallback, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouchActionCallback, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnTouchMovedActionCallback OnTouchMovedActionCallback
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnTouchMovedActionCallback ?? (_OnTouchMovedActionCallback = new OnTouchMovedActionCallback(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouchMovedActionCallback, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouchMovedActionCallback, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnAxisCallback OnAxisCallback
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnAxisCallback ?? (_OnAxisCallback = new OnAxisCallback(((UnrealObject)this).NativePtr + __PropertyOffset_OnAxisCallback, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnAxisCallback, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe string AxisName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AxisName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AxisName), value);
		}
	}

	public unsafe FName Func_Name
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Func_Name));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Func_Name), value);
		}
	}

	public OnAnyKeyPressCallback OnAnyKeyPressCallback
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnAnyKeyPressCallback ?? (_OnAnyKeyPressCallback = new OnAnyKeyPressCallback(((UnrealObject)this).NativePtr + __PropertyOffset_OnAnyKeyPressCallback, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnAnyKeyPressCallback, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/HotPatch/TsHotFixActionHandle.TsHotFixActionHandle_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsHotFixActionHandle_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsHotFixActionHandle_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void OnAnyKeyPressAction(FKey? key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__OnAnyKeyPressAction_FunctionParams* ptr = (__OnAnyKeyPressAction_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnAnyKeyPressAction_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->key), ((UnrealObject)key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnAnyKeyPressAction_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnAnyKeyPressAction_NativeFunctionPtr), (void*)ptr, 1);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void ClearKeyBinding(APlayerController? controller)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ClearKeyBinding_FunctionParams* ptr = (__ClearKeyBinding_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ClearKeyBinding_NativeFunctionPtr), (void*)ptr, 1);
		ptr->controller = ((controller != null) ? ((UnrealObject)controller).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearKeyBinding_NativeFunctionPtr, (void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void AddAnyKeyPress(APlayerController? controller, FInputChord? chord)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		__AddAnyKeyPress_FunctionParams* ptr = (__AddAnyKeyPress_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddAnyKeyPress_NativeFunctionPtr), (void*)ptr, 1);
		ptr->controller = ((controller != null) ? ((UnrealObject)controller).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)chord != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FInputChord.StaticStruct(), (nint)(&ptr->chord), ((UnrealObject)chord).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddAnyKeyPress_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddAnyKeyPress_NativeFunctionPtr), (void*)ptr, 1);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void ClearAxisBinding(APlayerController? controller)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ClearAxisBinding_FunctionParams* ptr = (__ClearAxisBinding_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ClearAxisBinding_NativeFunctionPtr), (void*)ptr, 1);
		ptr->controller = ((controller != null) ? ((UnrealObject)controller).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearAxisBinding_NativeFunctionPtr, (void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void OnAxisInput(float value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnAxisInput_FunctionParams* ptr = (__OnAxisInput_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnAxisInput_NativeFunctionPtr), (void*)ptr, 1);
		ptr->value = value;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnAxisInput_NativeFunctionPtr, (void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void AddAxisBinding(string axisName, APlayerController? controller)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		__AddAxisBinding_FunctionParams* ptr = (__AddAxisBinding_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddAxisBinding_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->axisName), axisName);
		ptr->controller = ((controller != null) ? ((UnrealObject)controller).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddAxisBinding_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddAxisBinding_NativeFunctionPtr), (void*)ptr, 1);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void AddTouchMoveBinding(APlayerController? controller)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__AddTouchMoveBinding_FunctionParams* ptr = (__AddTouchMoveBinding_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddTouchMoveBinding_NativeFunctionPtr), (void*)ptr, 1);
		ptr->controller = ((controller != null) ? ((UnrealObject)controller).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddTouchMoveBinding_NativeFunctionPtr, (void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void OnTouchMoveAction(ETouchIndex touchindex, FVector position)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__OnTouchMoveAction_FunctionParams* ptr = (__OnTouchMoveAction_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnTouchMoveAction_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->touchindex, TEnumAsByte<ETouchIndex>.op_Implicit(touchindex));
		Unsafe.Write(&ptr->position, position);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnTouchMoveAction_NativeFunctionPtr, (void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void ClearActionBinding(APlayerController? controller)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ClearActionBinding_FunctionParams* ptr = (__ClearActionBinding_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ClearActionBinding_NativeFunctionPtr), (void*)ptr, 1);
		ptr->controller = ((controller != null) ? ((UnrealObject)controller).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearActionBinding_NativeFunctionPtr, (void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void OnTouchReleaseAction(ETouchIndex touchIndex, FVector position)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__OnTouchReleaseAction_FunctionParams* ptr = (__OnTouchReleaseAction_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnTouchReleaseAction_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->touchIndex, TEnumAsByte<ETouchIndex>.op_Implicit(touchIndex));
		Unsafe.Write(&ptr->position, position);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnTouchReleaseAction_NativeFunctionPtr, (void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void OnTouchPressAction(ETouchIndex touchIndex, FVector position)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__OnTouchPressAction_FunctionParams* ptr = (__OnTouchPressAction_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnTouchPressAction_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->touchIndex, TEnumAsByte<ETouchIndex>.op_Implicit(touchIndex));
		Unsafe.Write(&ptr->position, position);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnTouchPressAction_NativeFunctionPtr, (void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void AddTouchReleaseBinding(APlayerController? controller)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__AddTouchReleaseBinding_FunctionParams* ptr = (__AddTouchReleaseBinding_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddTouchReleaseBinding_NativeFunctionPtr), (void*)ptr, 1);
		ptr->controller = ((controller != null) ? ((UnrealObject)controller).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddTouchReleaseBinding_NativeFunctionPtr, (void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void AddTouchPressBinding(APlayerController? controller)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__AddTouchPressBinding_FunctionParams* ptr = (__AddTouchPressBinding_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddTouchPressBinding_NativeFunctionPtr), (void*)ptr, 1);
		ptr->controller = ((controller != null) ? ((UnrealObject)controller).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddTouchPressBinding_NativeFunctionPtr, (void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void AddReleaseBinding(string actionName, APlayerController? controller)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		__AddReleaseBinding_FunctionParams* ptr = (__AddReleaseBinding_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddReleaseBinding_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->actionName), actionName);
		ptr->controller = ((controller != null) ? ((UnrealObject)controller).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddReleaseBinding_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddReleaseBinding_NativeFunctionPtr), (void*)ptr, 1);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void AddPressBinding(string actionName, APlayerController? controller)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		__AddPressBinding_FunctionParams* ptr = (__AddPressBinding_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddPressBinding_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->actionName), actionName);
		ptr->controller = ((controller != null) ? ((UnrealObject)controller).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddPressBinding_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddPressBinding_NativeFunctionPtr), (void*)ptr, 1);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void OnReleaseAction(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__OnReleaseAction_FunctionParams* ptr = (__OnReleaseAction_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnReleaseAction_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnReleaseAction_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnReleaseAction_NativeFunctionPtr), (void*)ptr, 1);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe virtual void OnPressAction(FKey? key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__OnPressAction_FunctionParams* ptr = (__OnPressAction_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnPressAction_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->key), ((UnrealObject)key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnPressAction_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnPressAction_NativeFunctionPtr), (void*)ptr, 1);
	}

	protected TsHotFixActionHandle_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
