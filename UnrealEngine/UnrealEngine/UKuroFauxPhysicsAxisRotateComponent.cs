#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFauxPhysics.KuroFauxPhysicsAxisRotateComponent")]
[UnrealStructLayout(880, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 880)]
public class UKuroFauxPhysicsAxisRotateComponent : UKuroFauxPhysicsRotateComponentBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFauxPhysics.KuroFauxPhysicsAxisRotateComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LocalRotationAxis;

	internal static int __PropertyOffset_bConstrain;

	internal static int __PropertyOffset_ConstrainAngleMin;

	internal static int __PropertyOffset_ConstrainAngleMax;

	internal static int __PropertyOffset_ConstrainBounce;

	internal static int __PropertyOffset_ImpactMinStrength;

	internal static int __PropertyOffset_MinTimeBetweenImpacts;

	internal static int __PropertyOffset_OnMinConstraintHit;

	private FKuroFauxPhysicsAxisRotateConstraintHit? _OnMinConstraintHit;

	internal static int __PropertyOffset_OnMaxConstraintHit;

	private FKuroFauxPhysicsAxisRotateConstraintHit? _OnMaxConstraintHit;

	public unsafe FVector LocalRotationAxis
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LocalRotationAxis);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LocalRotationAxis) = value;
		}
	}

	public unsafe bool bConstrain
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bConstrain);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bConstrain) = value;
		}
	}

	public unsafe float ConstrainAngleMin
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConstrainAngleMin);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConstrainAngleMin) = value;
		}
	}

	public unsafe float ConstrainAngleMax
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConstrainAngleMax);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConstrainAngleMax) = value;
		}
	}

	public unsafe float ConstrainBounce
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConstrainBounce);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConstrainBounce) = value;
		}
	}

	public unsafe float ImpactMinStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ImpactMinStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ImpactMinStrength) = value;
		}
	}

	public unsafe float MinTimeBetweenImpacts
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinTimeBetweenImpacts);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinTimeBetweenImpacts) = value;
		}
	}

	public FKuroFauxPhysicsAxisRotateConstraintHit OnMinConstraintHit
	{
		get
		{
			FastCheckIsValid();
			return _OnMinConstraintHit ?? (_OnMinConstraintHit = new FKuroFauxPhysicsAxisRotateConstraintHit(NativePtr + __PropertyOffset_OnMinConstraintHit, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnMinConstraintHit, value?.NativePtr ?? 0);
		}
	}

	public FKuroFauxPhysicsAxisRotateConstraintHit OnMaxConstraintHit
	{
		get
		{
			FastCheckIsValid();
			return _OnMaxConstraintHit ?? (_OnMaxConstraintHit = new FKuroFauxPhysicsAxisRotateConstraintHit(NativePtr + __PropertyOffset_OnMaxConstraintHit, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnMaxConstraintHit, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroFauxPhysicsAxisRotateComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroFauxPhysicsAxisRotateComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public float GetCurrentAlphaBetweenConstraints()
	{
		return __GetCurrentAlphaBetweenConstraints_Internal(NativePtr);
	}

	public void ApplyAngularMovement(float AngleRadians)
	{
		__ApplyAngularMovement_Internal(NativePtr, AngleRadians);
	}

	public void ApplyAngularImpulse(float AngularImpulseRadians)
	{
		__ApplyAngularImpulse_Internal(NativePtr, AngularImpulseRadians);
	}

	public void ApplyAngularForce(float AngularForceRadians)
	{
		__ApplyAngularForce_Internal(NativePtr, AngularForceRadians);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentAlphaBetweenConstraints_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyAngularMovement_Internal(nint @this, float AngleRadians);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyAngularImpulse_Internal(nint @this, float AngularImpulseRadians);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyAngularForce_Internal(nint @this, float AngularForceRadians);

	static UKuroFauxPhysicsAxisRotateComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFauxPhysics.KuroFauxPhysicsAxisRotateComponent");
	}

	protected UKuroFauxPhysicsAxisRotateComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
