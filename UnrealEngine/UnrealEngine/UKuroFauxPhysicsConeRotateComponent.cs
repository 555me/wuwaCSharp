#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFauxPhysics.KuroFauxPhysicsConeRotateComponent")]
[UnrealStructLayout(896, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 896)]
public class UKuroFauxPhysicsConeRotateComponent : UKuroFauxPhysicsRotateComponentBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFauxPhysics.KuroFauxPhysicsConeRotateComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ConeAngle;

	internal static int __PropertyOffset_LocalConeDirection;

	internal static int __PropertyOffset_ConstrainBounce;

	internal static int __PropertyOffset_bConstrainTwist;

	internal static int __PropertyOffset_ImpactMinStrength;

	internal static int __PropertyOffset_MinTimeBetweenImpacts;

	internal static int __PropertyOffset_OnConstraintHit;

	private FKuroPhysicsConeRotateConstraintHit? _OnConstraintHit;

	public unsafe float ConeAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConeAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConeAngle) = value;
		}
	}

	public unsafe FVector LocalConeDirection
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LocalConeDirection);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LocalConeDirection) = value;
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

	public unsafe bool bConstrainTwist
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bConstrainTwist);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bConstrainTwist) = value;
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

	public FKuroPhysicsConeRotateConstraintHit OnConstraintHit
	{
		get
		{
			FastCheckIsValid();
			return _OnConstraintHit ?? (_OnConstraintHit = new FKuroPhysicsConeRotateConstraintHit(NativePtr + __PropertyOffset_OnConstraintHit, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnConstraintHit, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroFauxPhysicsConeRotateComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroFauxPhysicsConeRotateComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroFauxPhysicsConeRotateComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFauxPhysics.KuroFauxPhysicsConeRotateComponent");
	}

	protected UKuroFauxPhysicsConeRotateComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
