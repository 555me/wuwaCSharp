#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCrowdAi.KuroCrowdAiBoidInstanceSequenceProxyRouter")]
[UnrealStructLayout(1288, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1288)]
public class AKuroCrowdAiBoidInstanceSequenceProxyRouter : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroCrowdAi.KuroCrowdAiBoidInstanceSequenceProxyRouter";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ProxyActorToBoidId;

	private TMap<AKuroCrowdAiBoidInstanceSequenceProxy, int>? _ProxyActorToBoidId;

	internal static int __PropertyOffset_BoidIdToProxyActor;

	private TMap<int, AKuroCrowdAiBoidInstanceSequenceProxy>? _BoidIdToProxyActor;

	internal static int __PropertyOffset_CrowdAiSubsystem;

	internal static int __PropertyOffset_ProxyActorsBusyRouting;

	private TSet<AKuroCrowdAiBoidInstanceSequenceProxy>? _ProxyActorsBusyRouting;

	public TMap<AKuroCrowdAiBoidInstanceSequenceProxy, int> ProxyActorToBoidId
	{
		get
		{
			FastCheckIsValid();
			return _ProxyActorToBoidId ?? (_ProxyActorToBoidId = new TMap<AKuroCrowdAiBoidInstanceSequenceProxy, int>(NativePtr + __PropertyOffset_ProxyActorToBoidId, this));
		}
		set
		{
			ProxyActorToBoidId.CopyAssign(value);
		}
	}

	public TMap<int, AKuroCrowdAiBoidInstanceSequenceProxy> BoidIdToProxyActor
	{
		get
		{
			FastCheckIsValid();
			return _BoidIdToProxyActor ?? (_BoidIdToProxyActor = new TMap<int, AKuroCrowdAiBoidInstanceSequenceProxy>(NativePtr + __PropertyOffset_BoidIdToProxyActor, this));
		}
		set
		{
			BoidIdToProxyActor.CopyAssign(value);
		}
	}

	public unsafe UKuroCrowdAiSubsystem? CrowdAiSubsystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroCrowdAiSubsystem>((void**)(NativePtr + __PropertyOffset_CrowdAiSubsystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CrowdAiSubsystem), value);
		}
	}

	public TSet<AKuroCrowdAiBoidInstanceSequenceProxy> ProxyActorsBusyRouting
	{
		get
		{
			FastCheckIsValid();
			return _ProxyActorsBusyRouting ?? (_ProxyActorsBusyRouting = new TSet<AKuroCrowdAiBoidInstanceSequenceProxy>(NativePtr + __PropertyOffset_ProxyActorsBusyRouting, this));
		}
		set
		{
			ProxyActorsBusyRouting.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroCrowdAiBoidInstanceSequenceProxyRouter()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroCrowdAiBoidInstanceSequenceProxyRouter(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool RemoveRouteByProxyActor(AKuroCrowdAiBoidInstanceSequenceProxy? ProxyActor)
	{
		return __RemoveRouteByProxyActor_Internal(NativePtr, ProxyActor?.NativePtr ?? IntPtr.Zero);
	}

	public bool RemoveRouteByBoidId(int BoidId)
	{
		return __RemoveRouteByBoidId_Internal(NativePtr, BoidId);
	}

	public int GetRouteTarget(AKuroCrowdAiBoidInstanceSequenceProxy? ProxyActor)
	{
		return __GetRouteTarget_Internal(NativePtr, ProxyActor?.NativePtr ?? IntPtr.Zero);
	}

	public AKuroCrowdAiBoidInstanceSequenceProxy? GetRouteSource(int BoidId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AKuroCrowdAiBoidInstanceSequenceProxy>(__GetRouteSource_Internal(NativePtr, BoidId));
	}

	public void ClearRoute()
	{
		__ClearRoute_Internal(NativePtr);
	}

	public bool AddRoute(AKuroCrowdAiBoidInstanceSequenceProxy? ProxyActor, int InstanceId)
	{
		return __AddRoute_Internal(NativePtr, ProxyActor?.NativePtr ?? IntPtr.Zero, InstanceId);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveRouteByProxyActor_Internal(nint @this, nint ProxyActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveRouteByBoidId_Internal(nint @this, int BoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetRouteTarget_Internal(nint @this, nint ProxyActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRouteSource_Internal(nint @this, int BoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearRoute_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddRoute_Internal(nint @this, nint ProxyActor, int InstanceId);

	static AKuroCrowdAiBoidInstanceSequenceProxyRouter()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCrowdAi.KuroCrowdAiBoidInstanceSequenceProxyRouter");
	}

	protected AKuroCrowdAiBoidInstanceSequenceProxyRouter(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
