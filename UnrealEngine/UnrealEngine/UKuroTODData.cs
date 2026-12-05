#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroTODData")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UKuroTODData : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroTODData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TODConfigs;

	private TArray<UKuroWeatherDataAsset>? _TODConfigs;

	internal static int __PropertyOffset_bSpecialBlend;

	internal static int __PropertyOffset_bPolarDaynight;

	internal static int __PropertyOffset_FixedSunHorizonAngle;

	internal static int __PropertyOffset_FixedSunVerticalAngle;

	internal static int __PropertyOffset_FixedTime;

	internal static int __PropertyOffset_bDayNightSwitchInPolarDayNight;

	internal static int __PropertyOffset_bCustomSunDirection;

	internal static int __PropertyOffset_TODSunHorizonAngle;

	internal static int __PropertyOffset_TODSunVerticalAngle;

	public TArray<UKuroWeatherDataAsset> TODConfigs
	{
		get
		{
			FastCheckIsValid();
			return _TODConfigs ?? (_TODConfigs = new TArray<UKuroWeatherDataAsset>(NativePtr + __PropertyOffset_TODConfigs, this));
		}
		set
		{
			TODConfigs.CopyAssign(value);
		}
	}

	public unsafe bool bSpecialBlend
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSpecialBlend);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSpecialBlend) = value;
		}
	}

	public unsafe bool bPolarDaynight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPolarDaynight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPolarDaynight) = value;
		}
	}

	public unsafe float FixedSunHorizonAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FixedSunHorizonAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FixedSunHorizonAngle) = value;
		}
	}

	public unsafe float FixedSunVerticalAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FixedSunVerticalAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FixedSunVerticalAngle) = value;
		}
	}

	public unsafe float FixedTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FixedTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FixedTime) = value;
		}
	}

	public unsafe bool bDayNightSwitchInPolarDayNight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDayNightSwitchInPolarDayNight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDayNightSwitchInPolarDayNight) = value;
		}
	}

	public unsafe bool bCustomSunDirection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCustomSunDirection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCustomSunDirection) = value;
		}
	}

	public unsafe float TODSunHorizonAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TODSunHorizonAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TODSunHorizonAngle) = value;
		}
	}

	public unsafe float TODSunVerticalAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TODSunVerticalAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TODSunVerticalAngle) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTODData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTODData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroTODData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroTODData");
	}

	protected UKuroTODData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
