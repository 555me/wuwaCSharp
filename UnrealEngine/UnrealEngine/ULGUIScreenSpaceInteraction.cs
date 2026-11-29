using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIScreenSpaceInteraction")]
[UnrealStructLayout(672, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 672)]
public class ULGUIScreenSpaceInteraction : ULGUI_UIRaycaster, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIScreenSpaceInteraction";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_clickThreshold;

	internal static int __PropertyOffset_holdToDrag;

	internal static int __PropertyOffset_holdToDragTime;

	public unsafe float clickThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_clickThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_clickThreshold) = value;
		}
	}

	public unsafe bool holdToDrag
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_holdToDrag);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_holdToDrag) = value;
		}
	}

	public unsafe float holdToDragTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_holdToDragTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_holdToDragTime) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIScreenSpaceInteraction()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIScreenSpaceInteraction(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetHoldToDragTime(float value)
	{
		__SetHoldToDragTime_Internal(NativePtr, value);
	}

	public void SetHoldToDrag(bool value)
	{
		__SetHoldToDrag_Internal(NativePtr, value);
	}

	public void SetClickThreshold(float value)
	{
		__SetClickThreshold_Internal(NativePtr, value);
	}

	public float GetHoldToDragTime()
	{
		return __GetHoldToDragTime_Internal(NativePtr);
	}

	public bool GetHoldToDrag()
	{
		return __GetHoldToDrag_Internal(NativePtr);
	}

	public float GetClickThreshold()
	{
		return __GetClickThreshold_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHoldToDragTime_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHoldToDrag_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClickThreshold_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetHoldToDragTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHoldToDrag_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetClickThreshold_Internal(nint @this);

	static ULGUIScreenSpaceInteraction()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIScreenSpaceInteraction");
	}

	protected ULGUIScreenSpaceInteraction(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
