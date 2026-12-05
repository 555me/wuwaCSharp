#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BodyInstance")]
[UnrealStructLayout(424, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 424)]
public class FBodyInstance : FBodyInstanceCore, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BodyInstance";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ObjectType;

	internal static int __PropertyOffset_CollisionEnabled;

	internal static int __PropertyOffset_DOFMode;

	internal static int __PropertyOffset_bUseCCD;

	internal static byte __PropertyMask_bUseCCD;

	internal static int __PropertyOffset_bIgnoreAnalyticCollisions;

	internal static byte __PropertyMask_bIgnoreAnalyticCollisions;

	internal static int __PropertyOffset_bNotifyRigidBodyCollision;

	internal static byte __PropertyMask_bNotifyRigidBodyCollision;

	internal static int __PropertyOffset_bLockTranslation;

	internal static byte __PropertyMask_bLockTranslation;

	internal static int __PropertyOffset_bLockRotation;

	internal static byte __PropertyMask_bLockRotation;

	internal static int __PropertyOffset_bLockXTranslation;

	internal static byte __PropertyMask_bLockXTranslation;

	internal static int __PropertyOffset_bLockYTranslation;

	internal static byte __PropertyMask_bLockYTranslation;

	internal static int __PropertyOffset_bLockZTranslation;

	internal static byte __PropertyMask_bLockZTranslation;

	internal static int __PropertyOffset_bLockXRotation;

	internal static byte __PropertyMask_bLockXRotation;

	internal static int __PropertyOffset_bLockYRotation;

	internal static byte __PropertyMask_bLockYRotation;

	internal static int __PropertyOffset_bLockZRotation;

	internal static byte __PropertyMask_bLockZRotation;

	internal static int __PropertyOffset_bOverrideMaxAngularVelocity;

	internal static byte __PropertyMask_bOverrideMaxAngularVelocity;

	internal static int __PropertyOffset_bOverrideMaxDepenetrationVelocity;

	internal static byte __PropertyMask_bOverrideMaxDepenetrationVelocity;

	internal static int __PropertyOffset_bOverrideWalkableSlopeOnInstance;

	internal static byte __PropertyMask_bOverrideWalkableSlopeOnInstance;

	internal static int __PropertyOffset_bInterpolateWhenSubStepping;

	internal static byte __PropertyMask_bInterpolateWhenSubStepping;

	internal static int __PropertyOffset_CollisionProfileName;

	internal static int __PropertyOffset_PositionSolverIterationCount;

	internal static int __PropertyOffset_VelocitySolverIterationCount;

	internal static int __PropertyOffset_CollisionResponses;

	private FCollisionResponse? _CollisionResponses;

	internal static int __PropertyOffset_MaxDepenetrationVelocity;

	internal static int __PropertyOffset_MassInKgOverride;

	internal static int __PropertyOffset_LinearDamping;

	internal static int __PropertyOffset_AngularDamping;

	internal static int __PropertyOffset_CustomDOFPlaneNormal;

	internal static int __PropertyOffset_COMNudge;

	internal static int __PropertyOffset_MassScale;

	internal static int __PropertyOffset_InertiaTensorScale;

	internal static int __PropertyOffset_PhysMaterialOverride;

	internal static int __PropertyOffset_ComplexPhysMaterialOverride;

	private TArray<UPhysicalMaterial>? _ComplexPhysMaterialOverride;

	internal static int __PropertyOffset_MaxAngularVelocity;

	internal static int __PropertyOffset_CustomSleepThresholdMultiplier;

	internal static int __PropertyOffset_StabilizationThresholdMultiplier;

	internal static int __PropertyOffset_PhysicsBlendWeight;

	public unsafe TEnumAsByte<ECollisionChannel> ObjectType
	{
		get
		{
			return *(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_ObjectType);
		}
		set
		{
			*(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_ObjectType) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionEnabled> CollisionEnabled
	{
		get
		{
			return *(TEnumAsByte<ECollisionEnabled>*)(NativePtr + __PropertyOffset_CollisionEnabled);
		}
		set
		{
			*(TEnumAsByte<ECollisionEnabled>*)(NativePtr + __PropertyOffset_CollisionEnabled) = value;
		}
	}

	public unsafe TEnumAsByte<EDOFMode> DOFMode
	{
		get
		{
			return *(TEnumAsByte<EDOFMode>*)(NativePtr + __PropertyOffset_DOFMode);
		}
		set
		{
			*(TEnumAsByte<EDOFMode>*)(NativePtr + __PropertyOffset_DOFMode) = value;
		}
	}

	public unsafe bool bUseCCD
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseCCD) & __PropertyMask_bUseCCD) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseCCD) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseCCD) & ~__PropertyMask_bUseCCD) | (value ? __PropertyMask_bUseCCD : 0));
		}
	}

	public unsafe bool bIgnoreAnalyticCollisions
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreAnalyticCollisions) & __PropertyMask_bIgnoreAnalyticCollisions) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreAnalyticCollisions) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreAnalyticCollisions) & ~__PropertyMask_bIgnoreAnalyticCollisions) | (value ? __PropertyMask_bIgnoreAnalyticCollisions : 0));
		}
	}

	public unsafe bool bNotifyRigidBodyCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNotifyRigidBodyCollision) & __PropertyMask_bNotifyRigidBodyCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNotifyRigidBodyCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNotifyRigidBodyCollision) & ~__PropertyMask_bNotifyRigidBodyCollision) | (value ? __PropertyMask_bNotifyRigidBodyCollision : 0));
		}
	}

	public unsafe bool bLockTranslation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLockTranslation) & __PropertyMask_bLockTranslation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLockTranslation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLockTranslation) & ~__PropertyMask_bLockTranslation) | (value ? __PropertyMask_bLockTranslation : 0));
		}
	}

	public unsafe bool bLockRotation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLockRotation) & __PropertyMask_bLockRotation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLockRotation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLockRotation) & ~__PropertyMask_bLockRotation) | (value ? __PropertyMask_bLockRotation : 0));
		}
	}

	public unsafe bool bLockXTranslation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLockXTranslation) & __PropertyMask_bLockXTranslation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLockXTranslation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLockXTranslation) & ~__PropertyMask_bLockXTranslation) | (value ? __PropertyMask_bLockXTranslation : 0));
		}
	}

	public unsafe bool bLockYTranslation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLockYTranslation) & __PropertyMask_bLockYTranslation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLockYTranslation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLockYTranslation) & ~__PropertyMask_bLockYTranslation) | (value ? __PropertyMask_bLockYTranslation : 0));
		}
	}

	public unsafe bool bLockZTranslation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLockZTranslation) & __PropertyMask_bLockZTranslation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLockZTranslation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLockZTranslation) & ~__PropertyMask_bLockZTranslation) | (value ? __PropertyMask_bLockZTranslation : 0));
		}
	}

	public unsafe bool bLockXRotation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLockXRotation) & __PropertyMask_bLockXRotation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLockXRotation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLockXRotation) & ~__PropertyMask_bLockXRotation) | (value ? __PropertyMask_bLockXRotation : 0));
		}
	}

	public unsafe bool bLockYRotation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLockYRotation) & __PropertyMask_bLockYRotation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLockYRotation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLockYRotation) & ~__PropertyMask_bLockYRotation) | (value ? __PropertyMask_bLockYRotation : 0));
		}
	}

	public unsafe bool bLockZRotation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLockZRotation) & __PropertyMask_bLockZRotation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLockZRotation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLockZRotation) & ~__PropertyMask_bLockZRotation) | (value ? __PropertyMask_bLockZRotation : 0));
		}
	}

	public unsafe bool bOverrideMaxAngularVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideMaxAngularVelocity) & __PropertyMask_bOverrideMaxAngularVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideMaxAngularVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideMaxAngularVelocity) & ~__PropertyMask_bOverrideMaxAngularVelocity) | (value ? __PropertyMask_bOverrideMaxAngularVelocity : 0));
		}
	}

	public unsafe bool bOverrideMaxDepenetrationVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideMaxDepenetrationVelocity) & __PropertyMask_bOverrideMaxDepenetrationVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideMaxDepenetrationVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideMaxDepenetrationVelocity) & ~__PropertyMask_bOverrideMaxDepenetrationVelocity) | (value ? __PropertyMask_bOverrideMaxDepenetrationVelocity : 0));
		}
	}

	public unsafe bool bOverrideWalkableSlopeOnInstance
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideWalkableSlopeOnInstance) & __PropertyMask_bOverrideWalkableSlopeOnInstance) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideWalkableSlopeOnInstance) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideWalkableSlopeOnInstance) & ~__PropertyMask_bOverrideWalkableSlopeOnInstance) | (value ? __PropertyMask_bOverrideWalkableSlopeOnInstance : 0));
		}
	}

	public unsafe bool bInterpolateWhenSubStepping
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInterpolateWhenSubStepping) & __PropertyMask_bInterpolateWhenSubStepping) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInterpolateWhenSubStepping) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInterpolateWhenSubStepping) & ~__PropertyMask_bInterpolateWhenSubStepping) | (value ? __PropertyMask_bInterpolateWhenSubStepping : 0));
		}
	}

	public unsafe FName CollisionProfileName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_CollisionProfileName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_CollisionProfileName) = value;
		}
	}

	public unsafe byte PositionSolverIterationCount
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_PositionSolverIterationCount);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_PositionSolverIterationCount) = value;
		}
	}

	public unsafe byte VelocitySolverIterationCount
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_VelocitySolverIterationCount);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_VelocitySolverIterationCount) = value;
		}
	}

	public FCollisionResponse CollisionResponses
	{
		get
		{
			FastCheckIsValid();
			return _CollisionResponses ?? (_CollisionResponses = new FCollisionResponse(NativePtr + __PropertyOffset_CollisionResponses, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCollisionResponse.StaticStruct(), NativePtr + __PropertyOffset_CollisionResponses, value.NativePtr);
		}
	}

	public unsafe float MaxDepenetrationVelocity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDepenetrationVelocity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDepenetrationVelocity) = value;
		}
	}

	public unsafe float MassInKgOverride
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MassInKgOverride);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MassInKgOverride) = value;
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

	public unsafe float AngularDamping
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AngularDamping);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AngularDamping) = value;
		}
	}

	public unsafe FVector CustomDOFPlaneNormal
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CustomDOFPlaneNormal);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CustomDOFPlaneNormal) = value;
		}
	}

	public unsafe FVector COMNudge
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_COMNudge);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_COMNudge) = value;
		}
	}

	public unsafe float MassScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MassScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MassScale) = value;
		}
	}

	public unsafe FVector InertiaTensorScale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_InertiaTensorScale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_InertiaTensorScale) = value;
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

	public TArray<UPhysicalMaterial> ComplexPhysMaterialOverride
	{
		get
		{
			FastCheckIsValid();
			return _ComplexPhysMaterialOverride ?? (_ComplexPhysMaterialOverride = new TArray<UPhysicalMaterial>(NativePtr + __PropertyOffset_ComplexPhysMaterialOverride, MemoryOwner ?? this));
		}
		set
		{
			ComplexPhysMaterialOverride.CopyAssign(value);
		}
	}

	public unsafe float MaxAngularVelocity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxAngularVelocity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxAngularVelocity) = value;
		}
	}

	public unsafe float CustomSleepThresholdMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomSleepThresholdMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomSleepThresholdMultiplier) = value;
		}
	}

	public unsafe float StabilizationThresholdMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StabilizationThresholdMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StabilizationThresholdMultiplier) = value;
		}
	}

	public unsafe float PhysicsBlendWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PhysicsBlendWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PhysicsBlendWeight) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.BodyInstance", ref _ScriptStructPtr);
	}

	public FBodyInstance()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBodyInstance(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBodyInstance(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBodyInstance(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBodyInstance(Pointer, MemoryOwner);
	}
}
