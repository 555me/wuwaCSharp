#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroDynamicGrassManager")]
[UnrealStructLayout(208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 208)]
public class UKuroDynamicGrassManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroDynamicGrassManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EntityActorMap;

	private TMap<int, TWeakObjectPtr<AActor>>? _EntityActorMap;

	public TMap<int, TWeakObjectPtr<AActor>> EntityActorMap
	{
		get
		{
			FastCheckIsValid();
			return _EntityActorMap ?? (_EntityActorMap = new TMap<int, TWeakObjectPtr<AActor>>(NativePtr + __PropertyOffset_EntityActorMap, this));
		}
		set
		{
			EntityActorMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroDynamicGrassManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroDynamicGrassManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void UnregisterGrassActor(in int ActorID)
	{
		fixed (int* ptr = &ActorID)
		{
			void* ptr2 = ptr;
			__UnregisterGrassActor_Internal(NativePtr, in ActorID);
		}
	}

	public unsafe bool ShouldGrassBeHiddenByEntity(in int ActorID)
	{
		fixed (int* ptr = &ActorID)
		{
			void* ptr2 = ptr;
			return __ShouldGrassBeHiddenByEntity_Internal(NativePtr, in ActorID);
		}
	}

	public unsafe void SetGrassActorVisibleByEntity(in int ActorID, bool bVisible, AActor? EntityActor)
	{
		fixed (int* ptr = &ActorID)
		{
			void* ptr2 = ptr;
			__SetGrassActorVisibleByEntity_Internal(NativePtr, in ActorID, bVisible, EntityActor?.NativePtr ?? IntPtr.Zero);
		}
	}

	public unsafe void SetGrassActorVisible(in int ActorID, bool bVisible)
	{
		fixed (int* ptr = &ActorID)
		{
			void* ptr2 = ptr;
			__SetGrassActorVisible_Internal(NativePtr, in ActorID, bVisible);
		}
	}

	public void SetAllGrassActorsVisible(bool bVisible)
	{
		__SetAllGrassActorsVisible_Internal(NativePtr, bVisible);
	}

	public unsafe bool IsGrassActorRegistered(in int ActorID)
	{
		fixed (int* ptr = &ActorID)
		{
			void* ptr2 = ptr;
			return __IsGrassActorRegistered_Internal(NativePtr, in ActorID);
		}
	}

	public static UKuroDynamicGrassManager? GetInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroDynamicGrassManager>(__GetInstance_Internal());
	}

	public void ClearAll()
	{
		__ClearAll_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterGrassActor_Internal(nint @this, in int ActorID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ShouldGrassBeHiddenByEntity_Internal(nint @this, in int ActorID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGrassActorVisibleByEntity_Internal(nint @this, in int ActorID, bool bVisible, nint EntityActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGrassActorVisible_Internal(nint @this, in int ActorID, bool bVisible);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllGrassActorsVisible_Internal(nint @this, bool bVisible);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGrassActorRegistered_Internal(nint @this, in int ActorID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstance_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAll_Internal(nint @this);

	static UKuroDynamicGrassManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroDynamicGrassManager");
	}

	protected UKuroDynamicGrassManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
