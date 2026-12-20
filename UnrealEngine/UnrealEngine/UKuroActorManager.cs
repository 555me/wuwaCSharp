using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroActorManager")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroActorManager : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroActorManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroActorManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroActorManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void UnregisterComponent(UActorComponent? Componet)
	{
		__UnregisterComponent_Internal(Componet?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static AActor? SpawnActor(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined, AActor? Owner = null, APawn? Instigator = null, bool bAsPoolActor = false)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__SpawnActor_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, in reference, CollisionHandlingOverride, Owner?.NativePtr ?? IntPtr.Zero, Instigator?.NativePtr ?? IntPtr.Zero, bAsPoolActor));
	}

	public static void ResetUObjectByCDO(UObject? Obj)
	{
		__ResetUObjectByCDO_Internal(Obj?.NativePtr ?? IntPtr.Zero);
	}

	public static void ResetUberGraph(UObject? Obj)
	{
		__ResetUberGraph_Internal(Obj?.NativePtr ?? IntPtr.Zero);
	}

	public static void ResetDelegates(AActor? Actor)
	{
		__ResetDelegates_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResetClassPropertyCache(UClassStackOnlyPtr Class);

	public static bool ResetActorToDefault(AActor? Actor)
	{
		return __ResetActorToDefault_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsPooledActor(AActor? Actor)
	{
		return __IsPooledActor_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsActorPoolEnable();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void InitActorManager();

	public static int GetResourceSizeBytes(AActor? Actor, bool isExclusive = true)
	{
		return __GetResourceSizeBytes_Internal(Actor?.NativePtr ?? IntPtr.Zero, isExclusive);
	}

	public static ULevelSequence? GetDummySequence()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__GetDummySequence_Internal());
	}

	public static TArray<string> GetAllAcquiredComponents(AActor? Actor)
	{
		return new TArray<string>(__GetAllAcquiredComponents_Internal(Actor?.NativePtr ?? IntPtr.Zero), null);
	}

	public static void DestroyActor(AActor? Actor)
	{
		__DestroyActor_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static AActor? D_SpawnActor(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined, AActor? Owner = null, APawn? Instigator = null, bool bAsPoolActor = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__D_SpawnActor_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, in reference, CollisionHandlingOverride, Owner?.NativePtr ?? IntPtr.Zero, Instigator?.NativePtr ?? IntPtr.Zero, bAsPoolActor));
	}

	public static bool ClearAcquiredComponents(AActor? Actor)
	{
		return __ClearAcquiredComponents_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Clear();

	public static int CalcUObjectMemory(UObject? Object, bool bIsGetDepends = false)
	{
		return __CalcUObjectMemory_Internal(Object?.NativePtr ?? IntPtr.Zero, bIsGetDepends);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterComponent_Internal(nint Componet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnActor_Internal(nint WorldContextObject, nint ActorClass, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride, nint Owner, nint Instigator, bool bAsPoolActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetUObjectByCDO_Internal(nint Obj);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetUberGraph_Internal(nint Obj);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetDelegates_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ResetActorToDefault_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPooledActor_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetResourceSizeBytes_Internal(nint Actor, bool isExclusive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDummySequence_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAllAcquiredComponents_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyActor_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_SpawnActor_Internal(nint WorldContextObject, nint ActorClass, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride, nint Owner, nint Instigator, bool bAsPoolActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ClearAcquiredComponents_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __CalcUObjectMemory_Internal(nint Object, bool bIsGetDepends);

	static UKuroActorManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroActorManager");
	}

	protected UKuroActorManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
