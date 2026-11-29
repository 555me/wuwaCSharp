using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUI_TouchInputModule")]
[UnrealStructLayout(296, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 296)]
public class ULGUI_TouchInputModule : ULGUI_PointerInputModule, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUI_TouchInputModule";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUI_TouchInputModule()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUI_TouchInputModule(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void RefreshProcessInput()
	{
		__RefreshProcessInput_Internal(NativePtr);
	}

	public void InputTouchTrigger(bool inTouchPress, int inTouchID, in FVector inTouchPointPosition)
	{
		__InputTouchTrigger_Internal(NativePtr, inTouchPress, inTouchID, in inTouchPointPosition);
	}

	public void InputTouchMoved(int inTouchID, in FVector inTouchPointPosition)
	{
		__InputTouchMoved_Internal(NativePtr, inTouchID, in inTouchPointPosition);
	}

	public unsafe void InputScroll(in float inAxisValue)
	{
		fixed (float* ptr = &inAxisValue)
		{
			void* ptr2 = ptr;
			__InputScroll_Internal(NativePtr, in inAxisValue);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshProcessInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputTouchTrigger_Internal(nint @this, bool inTouchPress, int inTouchID, in FVector inTouchPointPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputTouchMoved_Internal(nint @this, int inTouchID, in FVector inTouchPointPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputScroll_Internal(nint @this, in float inAxisValue);

	static ULGUI_TouchInputModule()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUI_TouchInputModule");
	}

	protected ULGUI_TouchInputModule(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
