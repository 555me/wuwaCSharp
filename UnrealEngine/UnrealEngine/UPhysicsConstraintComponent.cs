#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PhysicsConstraintComponent")]
[UnrealStructLayout(1312, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1312)]
public class UPhysicsConstraintComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PhysicsConstraintComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ConstraintActor1;

	internal static int __PropertyOffset_ConstraintActor2;

	internal static int __PropertyOffset_OnConstraintBroken;

	private FConstraintBrokenSignature? _OnConstraintBroken;

	public unsafe AActor? ConstraintActor1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_ConstraintActor1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ConstraintActor1), value);
		}
	}

	public unsafe AActor? ConstraintActor2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_ConstraintActor2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ConstraintActor2), value);
		}
	}

	public FConstraintBrokenSignature OnConstraintBroken
	{
		get
		{
			FastCheckIsValid();
			return _OnConstraintBroken ?? (_OnConstraintBroken = new FConstraintBrokenSignature(NativePtr + __PropertyOffset_OnConstraintBroken, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnConstraintBroken, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPhysicsConstraintComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPhysicsConstraintComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetOrientationDriveTwistAndSwing(bool bEnableTwistDrive, bool bEnableSwingDrive)
	{
		__SetOrientationDriveTwistAndSwing_Internal(NativePtr, bEnableTwistDrive, bEnableSwingDrive);
	}

	public void SetOrientationDriveSLERP(bool bEnableSLERP)
	{
		__SetOrientationDriveSLERP_Internal(NativePtr, bEnableSLERP);
	}

	public void SetLinearVelocityTarget(in FVector InVelTarget)
	{
		__SetLinearVelocityTarget_Internal(NativePtr, in InVelTarget);
	}

	public void SetLinearVelocityDrive(bool bEnableDriveX, bool bEnableDriveY, bool bEnableDriveZ)
	{
		__SetLinearVelocityDrive_Internal(NativePtr, bEnableDriveX, bEnableDriveY, bEnableDriveZ);
	}

	public void SetLinearPositionTarget(in FVector InPosTarget)
	{
		__SetLinearPositionTarget_Internal(NativePtr, in InPosTarget);
	}

	public void SetLinearPositionDrive(bool bEnableDriveX, bool bEnableDriveY, bool bEnableDriveZ)
	{
		__SetLinearPositionDrive_Internal(NativePtr, bEnableDriveX, bEnableDriveY, bEnableDriveZ);
	}

	public void SetLinearDriveParams(float PositionStrength, float VelocityStrength, float InForceLimit)
	{
		__SetLinearDriveParams_Internal(NativePtr, PositionStrength, VelocityStrength, InForceLimit);
	}

	public void SetLinearBreakable(bool bLinearBreakable, float LinearBreakThreshold)
	{
		__SetLinearBreakable_Internal(NativePtr, bLinearBreakable, LinearBreakThreshold);
	}

	public void SetDisableCollision(bool bDisableCollision)
	{
		__SetDisableCollision_Internal(NativePtr, bDisableCollision);
	}

	public void SetConstrainedComponents(UPrimitiveComponent? Component1, FName BoneName1, UPrimitiveComponent? Component2, FName BoneName2)
	{
		__SetConstrainedComponents_Internal(NativePtr, Component1?.NativePtr ?? IntPtr.Zero, BoneName1, Component2?.NativePtr ?? IntPtr.Zero, BoneName2);
	}

	public void SetAngularVelocityTarget(in FVector InVelTarget)
	{
		__SetAngularVelocityTarget_Internal(NativePtr, in InVelTarget);
	}

	public void SetAngularVelocityDriveTwistAndSwing(bool bEnableTwistDrive, bool bEnableSwingDrive)
	{
		__SetAngularVelocityDriveTwistAndSwing_Internal(NativePtr, bEnableTwistDrive, bEnableSwingDrive);
	}

	public void SetAngularVelocityDriveSLERP(bool bEnableSLERP)
	{
		__SetAngularVelocityDriveSLERP_Internal(NativePtr, bEnableSLERP);
	}

	public void SetAngularVelocityDrive(bool bEnableSwingDrive, bool bEnableTwistDrive)
	{
		__SetAngularVelocityDrive_Internal(NativePtr, bEnableSwingDrive, bEnableTwistDrive);
	}

	public void SetAngularTwistLimit(EAngularConstraintMotion ConstraintType, float TwistLimitAngle)
	{
		__SetAngularTwistLimit_Internal(NativePtr, ConstraintType, TwistLimitAngle);
	}

	public void SetAngularSwing2Limit(EAngularConstraintMotion MotionType, float Swing2LimitAngle)
	{
		__SetAngularSwing2Limit_Internal(NativePtr, MotionType, Swing2LimitAngle);
	}

	public void SetAngularSwing1Limit(EAngularConstraintMotion MotionType, float Swing1LimitAngle)
	{
		__SetAngularSwing1Limit_Internal(NativePtr, MotionType, Swing1LimitAngle);
	}

	public void SetAngularOrientationTarget(in FRotator InPosTarget)
	{
		__SetAngularOrientationTarget_Internal(NativePtr, in InPosTarget);
	}

	public void SetAngularOrientationDrive(bool bEnableSwingDrive, bool bEnableTwistDrive)
	{
		__SetAngularOrientationDrive_Internal(NativePtr, bEnableSwingDrive, bEnableTwistDrive);
	}

	public void SetAngularDriveParams(float PositionStrength, float VelocityStrength, float InForceLimit)
	{
		__SetAngularDriveParams_Internal(NativePtr, PositionStrength, VelocityStrength, InForceLimit);
	}

	public void SetAngularBreakable(bool bAngularBreakable, float AngularBreakThreshold)
	{
		__SetAngularBreakable_Internal(NativePtr, bAngularBreakable, AngularBreakThreshold);
	}

	public bool IsBroken()
	{
		return __IsBroken_Internal(NativePtr);
	}

	public float GetCurrentTwist()
	{
		return __GetCurrentTwist_Internal(NativePtr);
	}

	public float GetCurrentSwing2()
	{
		return __GetCurrentSwing2_Internal(NativePtr);
	}

	public float GetCurrentSwing1()
	{
		return __GetCurrentSwing1_Internal(NativePtr);
	}

	public unsafe void GetConstraintForce(ref FVector OutLinearForce, ref FVector OutAngularForce)
	{
		fixed (FVector* ptr = &OutLinearForce)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &OutAngularForce)
			{
				void* ptr4 = ptr3;
				__GetConstraintForce_Internal(NativePtr, ref OutLinearForce, ref OutAngularForce);
			}
		}
	}

	public void BreakConstraint()
	{
		__BreakConstraint_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOrientationDriveTwistAndSwing_Internal(nint @this, bool bEnableTwistDrive, bool bEnableSwingDrive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOrientationDriveSLERP_Internal(nint @this, bool bEnableSLERP);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLinearVelocityTarget_Internal(nint @this, in FVector InVelTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLinearVelocityDrive_Internal(nint @this, bool bEnableDriveX, bool bEnableDriveY, bool bEnableDriveZ);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLinearPositionTarget_Internal(nint @this, in FVector InPosTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLinearPositionDrive_Internal(nint @this, bool bEnableDriveX, bool bEnableDriveY, bool bEnableDriveZ);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLinearDriveParams_Internal(nint @this, float PositionStrength, float VelocityStrength, float InForceLimit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLinearBreakable_Internal(nint @this, bool bLinearBreakable, float LinearBreakThreshold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDisableCollision_Internal(nint @this, bool bDisableCollision);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetConstrainedComponents_Internal(nint @this, nint Component1, FName BoneName1, nint Component2, FName BoneName2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularVelocityTarget_Internal(nint @this, in FVector InVelTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularVelocityDriveTwistAndSwing_Internal(nint @this, bool bEnableTwistDrive, bool bEnableSwingDrive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularVelocityDriveSLERP_Internal(nint @this, bool bEnableSLERP);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularVelocityDrive_Internal(nint @this, bool bEnableSwingDrive, bool bEnableTwistDrive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularTwistLimit_Internal(nint @this, TEnumAsByte<EAngularConstraintMotion> ConstraintType, float TwistLimitAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularSwing2Limit_Internal(nint @this, TEnumAsByte<EAngularConstraintMotion> MotionType, float Swing2LimitAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularSwing1Limit_Internal(nint @this, TEnumAsByte<EAngularConstraintMotion> MotionType, float Swing1LimitAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularOrientationTarget_Internal(nint @this, in FRotator InPosTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularOrientationDrive_Internal(nint @this, bool bEnableSwingDrive, bool bEnableTwistDrive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularDriveParams_Internal(nint @this, float PositionStrength, float VelocityStrength, float InForceLimit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularBreakable_Internal(nint @this, bool bAngularBreakable, float AngularBreakThreshold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsBroken_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentTwist_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentSwing2_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentSwing1_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetConstraintForce_Internal(nint @this, ref FVector OutLinearForce, ref FVector OutAngularForce);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakConstraint_Internal(nint @this);

	static UPhysicsConstraintComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PhysicsConstraintComponent");
	}

	protected UPhysicsConstraintComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
