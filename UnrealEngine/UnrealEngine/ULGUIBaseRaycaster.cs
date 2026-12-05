using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIBaseRaycaster")]
[UnrealStructLayout(624, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 624)]
public abstract class ULGUIBaseRaycaster : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIBaseRaycaster";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_depth;

	internal static int __PropertyOffset_rayLength;

	internal static int __PropertyOffset_traceChannel;

	internal static int __PropertyOffset_eventFireType;

	public unsafe int depth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_depth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_depth) = value;
		}
	}

	public unsafe float rayLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_rayLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_rayLength) = value;
		}
	}

	public unsafe TEnumAsByte<ETraceTypeQuery> traceChannel
	{
		get
		{
			return *(TEnumAsByte<ETraceTypeQuery>*)(NativePtr + __PropertyOffset_traceChannel);
		}
		set
		{
			*(TEnumAsByte<ETraceTypeQuery>*)(NativePtr + __PropertyOffset_traceChannel) = value;
		}
	}

	public unsafe ELGUIEventFireType eventFireType
	{
		get
		{
			return *(ELGUIEventFireType*)(NativePtr + __PropertyOffset_eventFireType);
		}
		set
		{
			*(ELGUIEventFireType*)(NativePtr + __PropertyOffset_eventFireType) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void DeactivateRaycaster()
	{
		__DeactivateRaycaster_Internal(NativePtr);
	}

	public void ActivateRaycaster()
	{
		__ActivateRaycaster_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeactivateRaycaster_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActivateRaycaster_Internal(nint @this);

	static ULGUIBaseRaycaster()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIBaseRaycaster");
	}

	protected ULGUIBaseRaycaster()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULGUIBaseRaycaster(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
