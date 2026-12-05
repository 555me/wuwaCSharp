#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroDemoInteractSubSystem")]
[UnrealStructLayout(168, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 168)]
public class UKuroDemoInteractSubSystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroDemoInteractSubSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnDemoInteractiveActorAdd;

	private FDemoInteractiveActorMapUpdateDelegate? _OnDemoInteractiveActorAdd;

	internal static int __PropertyOffset_OnDemoInteractiveActorRemove;

	private FDemoInteractiveActorMapUpdateDelegate? _OnDemoInteractiveActorRemove;

	internal static int __PropertyOffset_DemoInteractiveActorMap;

	private TMap<FName, AActor>? _DemoInteractiveActorMap;

	public FDemoInteractiveActorMapUpdateDelegate OnDemoInteractiveActorAdd
	{
		get
		{
			FastCheckIsValid();
			return _OnDemoInteractiveActorAdd ?? (_OnDemoInteractiveActorAdd = new FDemoInteractiveActorMapUpdateDelegate(NativePtr + __PropertyOffset_OnDemoInteractiveActorAdd, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDemoInteractiveActorAdd, value?.NativePtr ?? 0);
		}
	}

	public FDemoInteractiveActorMapUpdateDelegate OnDemoInteractiveActorRemove
	{
		get
		{
			FastCheckIsValid();
			return _OnDemoInteractiveActorRemove ?? (_OnDemoInteractiveActorRemove = new FDemoInteractiveActorMapUpdateDelegate(NativePtr + __PropertyOffset_OnDemoInteractiveActorRemove, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDemoInteractiveActorRemove, value?.NativePtr ?? 0);
		}
	}

	public TMap<FName, AActor> DemoInteractiveActorMap
	{
		get
		{
			FastCheckIsValid();
			return _DemoInteractiveActorMap ?? (_DemoInteractiveActorMap = new TMap<FName, AActor>(NativePtr + __PropertyOffset_DemoInteractiveActorMap, this));
		}
		set
		{
			DemoInteractiveActorMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroDemoInteractSubSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroDemoInteractSubSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public AActor? GetDemoInteractiveActor(FName ActorKey)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetDemoInteractiveActor_Internal(NativePtr, ActorKey));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDemoInteractiveActor_Internal(nint @this, FName ActorKey);

	static UKuroDemoInteractSubSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroDemoInteractSubSystem");
	}

	protected UKuroDemoInteractSubSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
