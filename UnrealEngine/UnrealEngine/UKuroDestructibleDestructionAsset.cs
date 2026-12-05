#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleDestructionAsset")]
[UnrealStructLayout(400, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 400)]
public class UKuroDestructibleDestructionAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleDestructionAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CollisionProfileName;

	private FCollisionProfileName? _CollisionProfileName;

	internal static int __PropertyOffset_TriggerCollisionProfileName;

	private FCollisionProfileName? _TriggerCollisionProfileName;

	internal static int __PropertyOffset_bProxyMeshComponentCanHit;

	internal static int __PropertyOffset_bProxyMeshComponentCanOverlap;

	internal static int __PropertyOffset_bIgnoreBullet;

	internal static int __PropertyOffset_BaseForce;

	internal static int __PropertyOffset_ImpulseFactor;

	internal static int __PropertyOffset_ImpulseFactor2;

	internal static int __PropertyOffset_DamageThreshold;

	internal static int __PropertyOffset_bUseDamage;

	internal static int __PropertyOffset_TotalDamageAmount;

	internal static int __PropertyOffset_bUseAttenuation;

	internal static int __PropertyOffset_bUseAutoDamageRadius;

	internal static int __PropertyOffset_DamageRadius;

	internal static int __PropertyOffset_bAddImpulseAtLocation;

	internal static int __PropertyOffset_bVelChange;

	internal static int __PropertyOffset_bAddAngularImpulse;

	internal static int __PropertyOffset_AngularImpulseFactor;

	internal static int __PropertyOffset_bUseEasing;

	internal static int __PropertyOffset_MaxEaseMass;

	internal static int __PropertyOffset_SourceType;

	internal static int __PropertyOffset_CurveAsset;

	internal static int __PropertyOffset_EasingType;

	internal static int __PropertyOffset_bUseLinearDamping;

	internal static int __PropertyOffset_LinearDamping;

	internal static int __PropertyOffset_bIgnoreUpdateOverlap;

	internal static int __PropertyOffset_StaticMeshSimulatePhysicsTime;

	internal static int __PropertyOffset_bCreateTrunksWhileApplyDamage;

	internal static int __PropertyOffset_TrunksCreateCountPerFrameMax;

	internal static int __PropertyOffset_TrunksCreateCountPerFrameWindowsRatio;

	internal static int __PropertyOffset_TrunksCreateCountPerFrameIOSRatio;

	internal static int __PropertyOffset_TrunksCreateCountPerFrameAndroidRatio;

	internal static int __PropertyOffset_TrunksCreateCountPerFrameMacRatio;

	internal static int __PropertyOffset_TrunksCreateCountPerFramePS5Ratio;

	internal static int __PropertyOffset_bAutoDestroyAfterStopSimulatePhysics;

	internal static int __PropertyOffset_bAddToGamePartition;

	internal static int __PropertyOffset_GamePartitionCellSize;

	internal static int __PropertyOffset_bTrunksKeepLinearVelocity;

	internal static int __PropertyOffset_bTrunksKeepAngularVelocity;

	internal static int __PropertyOffset_bTrunksOverrideLinearVelocity;

	internal static int __PropertyOffset_bTrunksOverrideAngularVelocity;

	internal static int __PropertyOffset_TrunksLinearVelocityOverride;

	internal static int __PropertyOffset_TrunksAngularVelocityInDegreesOverride;

	internal static int __PropertyOffset_PhysMaterialOverride;

	internal static int __PropertyOffset_Effect;

	private FKuroDestructibleEffect? _Effect;

	internal static int __PropertyOffset_DestructionEffect;

	private FKuroDestructibleEffect? _DestructionEffect;

	public FCollisionProfileName CollisionProfileName
	{
		get
		{
			FastCheckIsValid();
			return _CollisionProfileName ?? (_CollisionProfileName = new FCollisionProfileName(NativePtr + __PropertyOffset_CollisionProfileName, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCollisionProfileName.StaticStruct(), NativePtr + __PropertyOffset_CollisionProfileName, value.NativePtr);
		}
	}

	public FCollisionProfileName TriggerCollisionProfileName
	{
		get
		{
			FastCheckIsValid();
			return _TriggerCollisionProfileName ?? (_TriggerCollisionProfileName = new FCollisionProfileName(NativePtr + __PropertyOffset_TriggerCollisionProfileName, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCollisionProfileName.StaticStruct(), NativePtr + __PropertyOffset_TriggerCollisionProfileName, value.NativePtr);
		}
	}

	public unsafe bool bProxyMeshComponentCanHit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bProxyMeshComponentCanHit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bProxyMeshComponentCanHit) = value;
		}
	}

	public unsafe bool bProxyMeshComponentCanOverlap
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bProxyMeshComponentCanOverlap);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bProxyMeshComponentCanOverlap) = value;
		}
	}

	public unsafe bool bIgnoreBullet
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreBullet);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreBullet) = value;
		}
	}

	public unsafe float BaseForce
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BaseForce);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BaseForce) = value;
		}
	}

	public unsafe float ImpulseFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ImpulseFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ImpulseFactor) = value;
		}
	}

	public unsafe float ImpulseFactor2
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ImpulseFactor2);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ImpulseFactor2) = value;
		}
	}

	public unsafe float DamageThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DamageThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DamageThreshold) = value;
		}
	}

	public unsafe bool bUseDamage
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseDamage);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseDamage) = value;
		}
	}

	public unsafe float TotalDamageAmount
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TotalDamageAmount);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TotalDamageAmount) = value;
		}
	}

	public unsafe bool bUseAttenuation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAttenuation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAttenuation) = value;
		}
	}

	public unsafe bool bUseAutoDamageRadius
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAutoDamageRadius);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAutoDamageRadius) = value;
		}
	}

	public unsafe float DamageRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DamageRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DamageRadius) = value;
		}
	}

	public unsafe bool bAddImpulseAtLocation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAddImpulseAtLocation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAddImpulseAtLocation) = value;
		}
	}

	public unsafe bool bVelChange
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bVelChange);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bVelChange) = value;
		}
	}

	public unsafe bool bAddAngularImpulse
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAddAngularImpulse);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAddAngularImpulse) = value;
		}
	}

	public unsafe float AngularImpulseFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AngularImpulseFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AngularImpulseFactor) = value;
		}
	}

	public unsafe bool bUseEasing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseEasing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseEasing) = value;
		}
	}

	public unsafe float MaxEaseMass
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxEaseMass);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxEaseMass) = value;
		}
	}

	public unsafe ECurveSourceType SourceType
	{
		get
		{
			return *(ECurveSourceType*)(NativePtr + __PropertyOffset_SourceType);
		}
		set
		{
			*(ECurveSourceType*)(NativePtr + __PropertyOffset_SourceType) = value;
		}
	}

	public unsafe UCurveFloat? CurveAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_CurveAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CurveAsset), value);
		}
	}

	public unsafe EEasingType EasingType
	{
		get
		{
			return *(EEasingType*)(NativePtr + __PropertyOffset_EasingType);
		}
		set
		{
			*(EEasingType*)(NativePtr + __PropertyOffset_EasingType) = value;
		}
	}

	public unsafe bool bUseLinearDamping
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseLinearDamping);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseLinearDamping) = value;
		}
	}

	public unsafe float LinearDamping
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LinearDamping);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LinearDamping) = value;
		}
	}

	public unsafe bool bIgnoreUpdateOverlap
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreUpdateOverlap);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreUpdateOverlap) = value;
		}
	}

	public unsafe float StaticMeshSimulatePhysicsTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StaticMeshSimulatePhysicsTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StaticMeshSimulatePhysicsTime) = value;
		}
	}

	public unsafe bool bCreateTrunksWhileApplyDamage
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCreateTrunksWhileApplyDamage);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCreateTrunksWhileApplyDamage) = value;
		}
	}

	public unsafe byte TrunksCreateCountPerFrameMax
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFrameMax);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFrameMax) = value;
		}
	}

	public unsafe byte TrunksCreateCountPerFrameWindowsRatio
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFrameWindowsRatio);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFrameWindowsRatio) = value;
		}
	}

	public unsafe byte TrunksCreateCountPerFrameIOSRatio
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFrameIOSRatio);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFrameIOSRatio) = value;
		}
	}

	public unsafe byte TrunksCreateCountPerFrameAndroidRatio
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFrameAndroidRatio);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFrameAndroidRatio) = value;
		}
	}

	public unsafe byte TrunksCreateCountPerFrameMacRatio
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFrameMacRatio);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFrameMacRatio) = value;
		}
	}

	public unsafe byte TrunksCreateCountPerFramePS5Ratio
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFramePS5Ratio);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_TrunksCreateCountPerFramePS5Ratio) = value;
		}
	}

	public unsafe bool bAutoDestroyAfterStopSimulatePhysics
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoDestroyAfterStopSimulatePhysics);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoDestroyAfterStopSimulatePhysics) = value;
		}
	}

	public unsafe bool bAddToGamePartition
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAddToGamePartition);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAddToGamePartition) = value;
		}
	}

	public unsafe EGamePartitionCellSizeType GamePartitionCellSize
	{
		get
		{
			return *(EGamePartitionCellSizeType*)(NativePtr + __PropertyOffset_GamePartitionCellSize);
		}
		set
		{
			*(EGamePartitionCellSizeType*)(NativePtr + __PropertyOffset_GamePartitionCellSize) = value;
		}
	}

	public unsafe bool bTrunksKeepLinearVelocity
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTrunksKeepLinearVelocity);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTrunksKeepLinearVelocity) = value;
		}
	}

	public unsafe bool bTrunksKeepAngularVelocity
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTrunksKeepAngularVelocity);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTrunksKeepAngularVelocity) = value;
		}
	}

	public unsafe bool bTrunksOverrideLinearVelocity
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTrunksOverrideLinearVelocity);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTrunksOverrideLinearVelocity) = value;
		}
	}

	public unsafe bool bTrunksOverrideAngularVelocity
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTrunksOverrideAngularVelocity);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTrunksOverrideAngularVelocity) = value;
		}
	}

	public unsafe FVector TrunksLinearVelocityOverride
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_TrunksLinearVelocityOverride);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_TrunksLinearVelocityOverride) = value;
		}
	}

	public unsafe FVector TrunksAngularVelocityInDegreesOverride
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_TrunksAngularVelocityInDegreesOverride);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_TrunksAngularVelocityInDegreesOverride) = value;
		}
	}

	public unsafe UPhysicalMaterial? PhysMaterialOverride
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicalMaterial>((void**)(NativePtr + __PropertyOffset_PhysMaterialOverride));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PhysMaterialOverride), value);
		}
	}

	public FKuroDestructibleEffect Effect
	{
		get
		{
			FastCheckIsValid();
			return _Effect ?? (_Effect = new FKuroDestructibleEffect(NativePtr + __PropertyOffset_Effect, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroDestructibleEffect.StaticStruct(), NativePtr + __PropertyOffset_Effect, value.NativePtr);
		}
	}

	public FKuroDestructibleEffect DestructionEffect
	{
		get
		{
			FastCheckIsValid();
			return _DestructionEffect ?? (_DestructionEffect = new FKuroDestructibleEffect(NativePtr + __PropertyOffset_DestructionEffect, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroDestructibleEffect.StaticStruct(), NativePtr + __PropertyOffset_DestructionEffect, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroDestructibleDestructionAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroDestructibleDestructionAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroDestructibleDestructionAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleDestructionAsset");
	}

	protected UKuroDestructibleDestructionAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
