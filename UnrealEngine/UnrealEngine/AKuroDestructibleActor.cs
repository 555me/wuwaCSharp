#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleActor")]
[UnrealStructLayout(1408, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1408)]
public class AKuroDestructibleActor : AActor, IUnrealUObject, IUnrealObject, IBulletHitActorInterface, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IBulletHitActorInterface;

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KuroDestructibleAsset;

	internal static int __PropertyOffset_KuroDestructibleDestructionAsset;

	internal static int __PropertyOffset_bUseDummyHurtOrigin;

	internal static int __PropertyOffset_DummyHurtOrigin;

	internal static int __PropertyOffset_TrunksInitializedDelegate;

	private FKuroDestructibleActorDelegateSignature? _TrunksInitializedDelegate;

	internal static int __PropertyOffset_StartDestruction;

	private FKuroDestructibleActorDelegateSignature? _StartDestruction;

	internal static int __PropertyOffset_PlayEffectPostInitialized;

	private FKuroDestructibleActorPlayEffectDelegateSignature? _PlayEffectPostInitialized;

	internal static int __PropertyOffset_PlayEffectWhenStartDestruction;

	private FKuroDestructibleActorPlayEffectDelegateSignature? _PlayEffectWhenStartDestruction;

	internal static int __PropertyOffset_StaticMeshChunkList;

	private TArray<UStaticMeshComponent>? _StaticMeshChunkList;

	internal static int __PropertyOffset_NewPoseableMeshComponent;

	internal static int __PropertyOffset_ProxyMeshComponent;

	public unsafe UKuroDestructibleAsset? KuroDestructibleAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroDestructibleAsset>((void**)(NativePtr + __PropertyOffset_KuroDestructibleAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroDestructibleAsset), value);
		}
	}

	public unsafe UKuroDestructibleDestructionAsset? KuroDestructibleDestructionAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroDestructibleDestructionAsset>((void**)(NativePtr + __PropertyOffset_KuroDestructibleDestructionAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroDestructibleDestructionAsset), value);
		}
	}

	public unsafe bool bUseDummyHurtOrigin
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseDummyHurtOrigin);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseDummyHurtOrigin) = value;
		}
	}

	public unsafe FVector DummyHurtOrigin
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_DummyHurtOrigin);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_DummyHurtOrigin) = value;
		}
	}

	public FKuroDestructibleActorDelegateSignature TrunksInitializedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _TrunksInitializedDelegate ?? (_TrunksInitializedDelegate = new FKuroDestructibleActorDelegateSignature(NativePtr + __PropertyOffset_TrunksInitializedDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_TrunksInitializedDelegate, value?.NativePtr ?? 0);
		}
	}

	public FKuroDestructibleActorDelegateSignature StartDestruction
	{
		get
		{
			FastCheckIsValid();
			return _StartDestruction ?? (_StartDestruction = new FKuroDestructibleActorDelegateSignature(NativePtr + __PropertyOffset_StartDestruction, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_StartDestruction, value?.NativePtr ?? 0);
		}
	}

	public FKuroDestructibleActorPlayEffectDelegateSignature PlayEffectPostInitialized
	{
		get
		{
			FastCheckIsValid();
			return _PlayEffectPostInitialized ?? (_PlayEffectPostInitialized = new FKuroDestructibleActorPlayEffectDelegateSignature(NativePtr + __PropertyOffset_PlayEffectPostInitialized, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_PlayEffectPostInitialized, value?.NativePtr ?? 0);
		}
	}

	public FKuroDestructibleActorPlayEffectDelegateSignature PlayEffectWhenStartDestruction
	{
		get
		{
			FastCheckIsValid();
			return _PlayEffectWhenStartDestruction ?? (_PlayEffectWhenStartDestruction = new FKuroDestructibleActorPlayEffectDelegateSignature(NativePtr + __PropertyOffset_PlayEffectWhenStartDestruction, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_PlayEffectWhenStartDestruction, value?.NativePtr ?? 0);
		}
	}

	public TArray<UStaticMeshComponent> StaticMeshChunkList
	{
		get
		{
			FastCheckIsValid();
			return _StaticMeshChunkList ?? (_StaticMeshChunkList = new TArray<UStaticMeshComponent>(NativePtr + __PropertyOffset_StaticMeshChunkList, this));
		}
		set
		{
			StaticMeshChunkList.CopyAssign(value);
		}
	}

	public unsafe UPoseableMeshComponent? NewPoseableMeshComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPoseableMeshComponent>((void**)(NativePtr + __PropertyOffset_NewPoseableMeshComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NewPoseableMeshComponent), value);
		}
	}

	public unsafe UStaticMeshComponent? ProxyMeshComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(NativePtr + __PropertyOffset_ProxyMeshComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ProxyMeshComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int IBulletHitActorInterface.InterfaceOffset()
	{
		return __InterfaceOffset_IBulletHitActorInterface;
	}

	public AKuroDestructibleActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroDestructibleActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ToggleTrunks()
	{
		__ToggleTrunks_Internal(NativePtr);
	}

	public void ToggleProxyMesh()
	{
		__ToggleProxyMesh_Internal(NativePtr);
	}

	public void TogglePoseableMesh()
	{
		__TogglePoseableMesh_Internal(NativePtr);
	}

	public void PreviewDestruction(bool bShowTrunks = true)
	{
		__PreviewDestruction_Internal(NativePtr, bShowTrunks);
	}

	public void OnProxyMeshHit(UPrimitiveComponent? HitComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, FVector NormalImpulse, in FHitResult? HitResult)
	{
		__OnProxyMeshHit_Internal(NativePtr, HitComponent?.NativePtr ?? IntPtr.Zero, OtherActor?.NativePtr ?? IntPtr.Zero, OtherComp?.NativePtr ?? IntPtr.Zero, NormalImpulse, (HitResult ?? new FHitResult()).NativePtr);
	}

	public void OnProxyMeshBeginOverlap(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex, bool bFromSweep, in FHitResult? SweepResult)
	{
		__OnProxyMeshBeginOverlap_Internal(NativePtr, OverlappedComponent?.NativePtr ?? IntPtr.Zero, OtherActor?.NativePtr ?? IntPtr.Zero, OtherComp?.NativePtr ?? IntPtr.Zero, OtherBodyIndex, bFromSweep, (SweepResult ?? new FHitResult()).NativePtr);
	}

	public void InsertToGamePartition()
	{
		__InsertToGamePartition_Internal(NativePtr);
	}

	public TArray<UStaticMeshComponent> GetTrunks()
	{
		return new TArray<UStaticMeshComponent>(__GetTrunks_Internal(NativePtr), null);
	}

	public UStaticMeshComponent? GetProxyMeshComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UStaticMeshComponent>(__GetProxyMeshComponent_Internal(NativePtr));
	}

	public int GetGamePartitionObjectID()
	{
		return __GetGamePartitionObjectID_Internal(NativePtr);
	}

	public void D_ApplyRadiusDamage(float BaseDamage, in FVectorDouble HurtOrigin, float DamageRadius, float ImpulseStrength, bool bFullDamage)
	{
		__D_ApplyRadiusDamage_Internal(NativePtr, BaseDamage, in HurtOrigin, DamageRadius, ImpulseStrength, bFullDamage);
	}

	public static void D_ApplyDamageForActorsInRange(UObject? WorldContextObject, in FVectorDouble HurtOrigin, double QuerySphereRadius, EGamePartitionCellSizeType GamePartitionCellSize = EGamePartitionCellSizeType.Default)
	{
		__D_ApplyDamageForActorsInRange_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in HurtOrigin, QuerySphereRadius, GamePartitionCellSize);
	}

	public void D_ApplyDamage(float DamageAmount, in FVectorDouble HitLocation, in FVectorDouble ImpulseDir, float ImpulseStrength)
	{
		__D_ApplyDamage_Internal(NativePtr, DamageAmount, in HitLocation, in ImpulseDir, ImpulseStrength);
	}

	public void ApplyRadiusDamage(float BaseDamage, in FVector HurtOrigin, float DamageRadius, float ImpulseStrength, bool bFullDamage)
	{
		__ApplyRadiusDamage_Internal(NativePtr, BaseDamage, in HurtOrigin, DamageRadius, ImpulseStrength, bFullDamage);
	}

	public void ApplyDamage(float DamageAmount, in FVector HitLocation, in FVector ImpulseDir, float ImpulseStrength)
	{
		__ApplyDamage_Internal(NativePtr, DamageAmount, in HitLocation, in ImpulseDir, ImpulseStrength);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleTrunks_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleProxyMesh_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TogglePoseableMesh_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PreviewDestruction_Internal(nint @this, bool bShowTrunks);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnProxyMeshHit_Internal(nint @this, nint HitComponent, nint OtherActor, nint OtherComp, FVector NormalImpulse, nint HitResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnProxyMeshBeginOverlap_Internal(nint @this, nint OverlappedComponent, nint OtherActor, nint OtherComp, int OtherBodyIndex, bool bFromSweep, nint SweepResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InsertToGamePartition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTrunks_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetProxyMeshComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetGamePartitionObjectID_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_ApplyRadiusDamage_Internal(nint @this, float BaseDamage, in FVectorDouble HurtOrigin, float DamageRadius, float ImpulseStrength, bool bFullDamage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_ApplyDamageForActorsInRange_Internal(nint WorldContextObject, in FVectorDouble HurtOrigin, double QuerySphereRadius, EGamePartitionCellSizeType GamePartitionCellSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_ApplyDamage_Internal(nint @this, float DamageAmount, in FVectorDouble HitLocation, in FVectorDouble ImpulseDir, float ImpulseStrength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyRadiusDamage_Internal(nint @this, float BaseDamage, in FVector HurtOrigin, float DamageRadius, float ImpulseStrength, bool bFullDamage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyDamage_Internal(nint @this, float DamageAmount, in FVector HitLocation, in FVector ImpulseDir, float ImpulseStrength);

	static AKuroDestructibleActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleActor");
	}

	protected AKuroDestructibleActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
