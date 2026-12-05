#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/OHNearby.OHNearbyNotify")]
[UnrealStructLayout(112, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 112)]
public class UOHNearbyNotify : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/OHNearby.OHNearbyNotify";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnTransferEvent;

	private FKuroNearbyTransferEvent? _OnTransferEvent;

	public FKuroNearbyTransferEvent OnTransferEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnTransferEvent ?? (_OnTransferEvent = new FKuroNearbyTransferEvent(NativePtr + __PropertyOffset_OnTransferEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTransferEvent, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UOHNearbyNotify()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UOHNearbyNotify(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetCompleteCallback(FKuroNearbyReceiveComplete? InCb)
	{
		__SetCompleteCallback_Internal(NativePtr, InCb?.NativePtr ?? 0);
	}

	public void ResetState()
	{
		__ResetState_Internal(NativePtr);
	}

	public int GetLastTransferState()
	{
		return __GetLastTransferState_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCompleteCallback_Internal(nint @this, nint InCb);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetLastTransferState_Internal(nint @this);

	static UOHNearbyNotify()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/OHNearby.OHNearbyNotify");
	}

	protected UOHNearbyNotify(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
