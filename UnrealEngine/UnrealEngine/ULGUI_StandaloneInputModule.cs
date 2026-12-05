using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUI_StandaloneInputModule")]
[UnrealStructLayout(304, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 304)]
public class ULGUI_StandaloneInputModule : ULGUI_PointerInputModule, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUI_StandaloneInputModule";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bOverrideMousePosition;

	public unsafe bool bOverrideMousePosition
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideMousePosition);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideMousePosition) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUI_StandaloneInputModule()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUI_StandaloneInputModule(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SimulationPointerTrigger(int pointerID, bool IsPressed)
	{
		__SimulationPointerTrigger_Internal(NativePtr, pointerID, IsPressed);
	}

	public bool SimulationPointerDownUp(int pointerID, UUIItem? UIItem, bool IsPressed, in FVector2D? ClickPivot = null)
	{
		return __SimulationPointerDownUp_Internal(NativePtr, pointerID, UIItem?.NativePtr ?? IntPtr.Zero, IsPressed, ClickPivot ?? new FVector2D
		{
			X = 0.5f,
			Y = 0.5f
		});
	}

	public bool SimulationLineTrace(int pointerID, UUIItem? UIItem, in FVector2D? ClickPivot = null)
	{
		return __SimulationLineTrace_Internal(NativePtr, pointerID, UIItem?.NativePtr ?? IntPtr.Zero, ClickPivot ?? new FVector2D
		{
			X = 0.5f,
			Y = 0.5f
		});
	}

	public void SetIsUseMouse(bool value)
	{
		__SetIsUseMouse_Internal(NativePtr, value);
	}

	public void SetIsForceChange(bool value)
	{
		__SetIsForceChange_Internal(NativePtr, value);
	}

	public void ResetNowIsTriggerPressed(int pointerID)
	{
		__ResetNowIsTriggerPressed_Internal(NativePtr, pointerID);
	}

	public void InputTrigger(bool inTriggerPress, EMouseButtonType inMouseButtonType = EMouseButtonType.Left)
	{
		__InputTrigger_Internal(NativePtr, inTriggerPress, inMouseButtonType);
	}

	public unsafe void InputScroll(in float inAxisValue)
	{
		fixed (float* ptr = &inAxisValue)
		{
			void* ptr2 = ptr;
			__InputScroll_Internal(NativePtr, in inAxisValue);
		}
	}

	public void InputOverrideMousePosition(in FVector2D inMousePosition)
	{
		__InputOverrideMousePosition_Internal(NativePtr, in inMousePosition);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SimulationPointerTrigger_Internal(nint @this, int pointerID, bool IsPressed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SimulationPointerDownUp_Internal(nint @this, int pointerID, nint UIItem, bool IsPressed, in FVector2D ClickPivot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SimulationLineTrace_Internal(nint @this, int pointerID, nint UIItem, in FVector2D ClickPivot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsUseMouse_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsForceChange_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetNowIsTriggerPressed_Internal(nint @this, int pointerID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputTrigger_Internal(nint @this, bool inTriggerPress, EMouseButtonType inMouseButtonType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputScroll_Internal(nint @this, in float inAxisValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputOverrideMousePosition_Internal(nint @this, in FVector2D inMousePosition);

	static ULGUI_StandaloneInputModule()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUI_StandaloneInputModule");
	}

	protected ULGUI_StandaloneInputModule(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
