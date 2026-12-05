using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroSceneEffectActor")]
[UnrealStructLayout(1104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1104)]
public class AKuroSceneEffectActor : AKuroEffectActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroSceneEffectActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bIsSceneEffectHidden;

	public unsafe bool bIsSceneEffectHidden
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsSceneEffectHidden);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsSceneEffectHidden) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroSceneEffectActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroSceneEffectActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void OnReceiveShowSceneEffectActor()
	{
		__OnReceiveShowSceneEffectActor_Internal(NativePtr);
	}

	public virtual void OnReceiveHideSceneEffectActor()
	{
		__OnReceiveHideSceneEffectActor_Internal(NativePtr);
	}

	public bool GetIsWorldPartitionActor()
	{
		return __GetIsWorldPartitionActor_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnReceiveShowSceneEffectActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnReceiveHideSceneEffectActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIsWorldPartitionActor_Internal(nint @this);

	static AKuroSceneEffectActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroSceneEffectActor");
	}

	protected AKuroSceneEffectActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
