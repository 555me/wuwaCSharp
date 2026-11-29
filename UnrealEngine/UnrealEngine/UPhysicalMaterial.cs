using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/PhysicsCore.PhysicalMaterial")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UPhysicalMaterial : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/PhysicsCore.PhysicalMaterial";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Friction;

	internal static int __PropertyOffset_StaticFriction;

	internal static int __PropertyOffset_bOverrideFrictionCombineMode;

	internal static int __PropertyOffset_Restitution;

	internal static int __PropertyOffset_bOverrideRestitutionCombineMode;

	internal static int __PropertyOffset_Density;

	internal static int __PropertyOffset_SleepLinearVelocityThreshold;

	internal static int __PropertyOffset_SleepAngularVelocityThreshold;

	internal static int __PropertyOffset_SleepCounterThreshold;

	internal static int __PropertyOffset_RaiseMassToPower;

	internal static int __PropertyOffset_DestructibleDamageThresholdScale;

	internal static int __PropertyOffset_SurfaceType;

	public unsafe float Friction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Friction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Friction) = value;
		}
	}

	public unsafe float StaticFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StaticFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StaticFriction) = value;
		}
	}

	public unsafe bool bOverrideFrictionCombineMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideFrictionCombineMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideFrictionCombineMode) = value;
		}
	}

	public unsafe float Restitution
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Restitution);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Restitution) = value;
		}
	}

	public unsafe bool bOverrideRestitutionCombineMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideRestitutionCombineMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideRestitutionCombineMode) = value;
		}
	}

	public unsafe float Density
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Density);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Density) = value;
		}
	}

	public unsafe float SleepLinearVelocityThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SleepLinearVelocityThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SleepLinearVelocityThreshold) = value;
		}
	}

	public unsafe float SleepAngularVelocityThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SleepAngularVelocityThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SleepAngularVelocityThreshold) = value;
		}
	}

	public unsafe int SleepCounterThreshold
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SleepCounterThreshold);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SleepCounterThreshold) = value;
		}
	}

	public unsafe float RaiseMassToPower
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RaiseMassToPower);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RaiseMassToPower) = value;
		}
	}

	public unsafe float DestructibleDamageThresholdScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DestructibleDamageThresholdScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DestructibleDamageThresholdScale) = value;
		}
	}

	public unsafe TEnumAsByte<EPhysicalSurface> SurfaceType
	{
		get
		{
			return *(TEnumAsByte<EPhysicalSurface>*)(NativePtr + __PropertyOffset_SurfaceType);
		}
		set
		{
			*(TEnumAsByte<EPhysicalSurface>*)(NativePtr + __PropertyOffset_SurfaceType) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPhysicalMaterial()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPhysicalMaterial(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UPhysicalMaterial()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/PhysicsCore.PhysicalMaterial");
	}

	protected UPhysicalMaterial(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
