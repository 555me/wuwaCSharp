using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ObjectPool")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UObjectPool : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.ObjectPool";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UObjectPool()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UObjectPool(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static AActor? SpawnActor(UObject? WorldContext, TSubclassOf<AActor> Class, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined, AActor? Owner = null, APawn? Instigator = null)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__SpawnActor_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, Class._NativePtr, in reference, CollisionHandlingOverride, Owner?.NativePtr ?? IntPtr.Zero, Instigator?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Preload();

	public static void DespawnActor(AActor? Actor, bool DestroyImmediately = false)
	{
		__DespawnActor_Internal(Actor?.NativePtr ?? IntPtr.Zero, DestroyImmediately);
	}

	public unsafe static AActor? D_SpawnActor(UObject? WorldContext, TSubclassOf<AActor> Class, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined, AActor? Owner = null, APawn? Instigator = null)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__D_SpawnActor_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, Class._NativePtr, in reference, CollisionHandlingOverride, Owner?.NativePtr ?? IntPtr.Zero, Instigator?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnActor_Internal(nint WorldContext, nint Class, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride, nint Owner, nint Instigator);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DespawnActor_Internal(nint Actor, bool DestroyImmediately);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_SpawnActor_Internal(nint WorldContext, nint Class, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride, nint Owner, nint Instigator);

	static UObjectPool()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.ObjectPool");
	}

	protected UObjectPool(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
