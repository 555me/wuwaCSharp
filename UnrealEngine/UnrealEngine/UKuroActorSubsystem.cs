#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KuroActorSubsystem")]
[UnrealStructLayout(656, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 656)]
public class UKuroActorSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.KuroActorSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnAddToSubsystem;

	private FActorSubsystemDelegate? _OnAddToSubsystem;

	internal static int __PropertyOffset_OnRemoveFromSubsystem;

	private FActorSubsystemDelegate? _OnRemoveFromSubsystem;

	public FActorSubsystemDelegate OnAddToSubsystem
	{
		get
		{
			FastCheckIsValid();
			return _OnAddToSubsystem ?? (_OnAddToSubsystem = new FActorSubsystemDelegate(NativePtr + __PropertyOffset_OnAddToSubsystem, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnAddToSubsystem, value?.NativePtr ?? 0);
		}
	}

	public FActorSubsystemDelegate OnRemoveFromSubsystem
	{
		get
		{
			FastCheckIsValid();
			return _OnRemoveFromSubsystem ?? (_OnRemoveFromSubsystem = new FActorSubsystemDelegate(NativePtr + __PropertyOffset_OnRemoveFromSubsystem, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRemoveFromSubsystem, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroActorSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroActorSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnRegisterEntity(int EntityId)
	{
		__UnRegisterEntity_Internal(NativePtr, EntityId);
	}

	public void RegisterEntity(int EntityId, bool bPreAwake = false)
	{
		__RegisterEntity_Internal(NativePtr, EntityId, bPreAwake);
	}

	public void RecordEntityModifiedActor(int EntityId)
	{
		__RecordEntityModifiedActor_Internal(NativePtr, EntityId);
	}

	public unsafe bool GetActorOriginalTransform(FName ActorKey, ref FTransform OutTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutTransform;
		bool result = __GetActorOriginalTransform_Internal(NativePtr, ActorKey, ref reference);
		OutTransform = reference;
		return result;
	}

	public AActor? GetActor(FName ActorKey)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetActor_Internal(NativePtr, ActorKey));
	}

	public unsafe bool D_GetActorOriginalTransform(UObject? WorldContext, FName ActorKey, ref FTransformDouble OutTransform)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = OutTransform;
		bool result = __D_GetActorOriginalTransform_Internal(NativePtr, WorldContext?.NativePtr ?? IntPtr.Zero, ActorKey, ref reference);
		OutTransform = reference;
		return result;
	}

	public unsafe static bool CheckAssetPlatformInclude(string ResourcePlatformTag)
	{
		FString ResourcePlatformTag2 = FString.AllocTemp(ResourcePlatformTag);
		bool result = __CheckAssetPlatformInclude_Internal(in ResourcePlatformTag2);
		FString.NativeDestruct(&ResourcePlatformTag2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnRegisterEntity_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterEntity_Internal(nint @this, int EntityId, bool bPreAwake);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RecordEntityModifiedActor_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetActorOriginalTransform_Internal(nint @this, FName ActorKey, ref FTransform OutTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActor_Internal(nint @this, FName ActorKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_GetActorOriginalTransform_Internal(nint @this, nint WorldContext, FName ActorKey, ref FTransformDouble OutTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CheckAssetPlatformInclude_Internal(in FString ResourcePlatformTag);

	static UKuroActorSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KuroActorSubsystem");
	}

	protected UKuroActorSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
