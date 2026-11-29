#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVehicle.MotorcycleConfigs")]
[UnrealStructLayout(1760, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1760)]
public class UMotorcycleConfigs : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroVehicle.MotorcycleConfigs";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GravityScale;

	internal static int __PropertyOffset_MotorAirFriction;

	internal static int __PropertyOffset_MotorBodyAngularLengths;

	internal static int __PropertyOffset_MotorBodyAngularRateInHitSpeed;

	private FMotorFloatRange? _MotorBodyAngularRateInHitSpeed;

	internal static int __PropertyOffset_HangRotateWeakenWhenTwoWheelOnGroup;

	internal static int __PropertyOffset_MotorFrontWheelHang;

	private FMotorHangConfigParams? _MotorFrontWheelHang;

	internal static int __PropertyOffset_MotorBackWheelHang;

	private FMotorHangConfigParams? _MotorBackWheelHang;

	internal static int __PropertyOffset_MotorAccelConfig;

	private FMotorAccelConfig? _MotorAccelConfig;

	public unsafe float GravityScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GravityScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GravityScale) = value;
		}
	}

	public unsafe float MotorAirFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MotorAirFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MotorAirFriction) = value;
		}
	}

	public unsafe FVector MotorBodyAngularLengths
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_MotorBodyAngularLengths);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_MotorBodyAngularLengths) = value;
		}
	}

	public FMotorFloatRange MotorBodyAngularRateInHitSpeed
	{
		get
		{
			FastCheckIsValid();
			return _MotorBodyAngularRateInHitSpeed ?? (_MotorBodyAngularRateInHitSpeed = new FMotorFloatRange(NativePtr + __PropertyOffset_MotorBodyAngularRateInHitSpeed, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_MotorBodyAngularRateInHitSpeed, value.NativePtr);
		}
	}

	public unsafe float HangRotateWeakenWhenTwoWheelOnGroup
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HangRotateWeakenWhenTwoWheelOnGroup);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HangRotateWeakenWhenTwoWheelOnGroup) = value;
		}
	}

	public FMotorHangConfigParams MotorFrontWheelHang
	{
		get
		{
			FastCheckIsValid();
			return _MotorFrontWheelHang ?? (_MotorFrontWheelHang = new FMotorHangConfigParams(NativePtr + __PropertyOffset_MotorFrontWheelHang, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorHangConfigParams.StaticStruct(), NativePtr + __PropertyOffset_MotorFrontWheelHang, value.NativePtr);
		}
	}

	public FMotorHangConfigParams MotorBackWheelHang
	{
		get
		{
			FastCheckIsValid();
			return _MotorBackWheelHang ?? (_MotorBackWheelHang = new FMotorHangConfigParams(NativePtr + __PropertyOffset_MotorBackWheelHang, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorHangConfigParams.StaticStruct(), NativePtr + __PropertyOffset_MotorBackWheelHang, value.NativePtr);
		}
	}

	public FMotorAccelConfig MotorAccelConfig
	{
		get
		{
			FastCheckIsValid();
			return _MotorAccelConfig ?? (_MotorAccelConfig = new FMotorAccelConfig(NativePtr + __PropertyOffset_MotorAccelConfig, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorAccelConfig.StaticStruct(), NativePtr + __PropertyOffset_MotorAccelConfig, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMotorcycleConfigs()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMotorcycleConfigs(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMotorcycleConfigs()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroVehicle.MotorcycleConfigs");
	}

	protected UMotorcycleConfigs(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
