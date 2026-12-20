using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroWeatherDataAsset")]
[UnrealStructLayout(6544, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 6544)]
public class UKuroWeatherDataAsset : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroWeatherDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UseOnlyOverrideProperty;

	internal static int __PropertyOffset_bPolarDaynight;

	internal static int __PropertyOffset_bSpecialBlend;

	internal static int __PropertyOffset_UseFixedTime;

	internal static int __PropertyOffset_FixedTime;

	internal static int __PropertyOffset_UseFixedSunAngle;

	internal static int __PropertyOffset_FixedSunHorizonAngle;

	internal static int __PropertyOffset_FixedSunVerticalAngle;

	internal static int __PropertyOffset_IsReversed;

	internal static int __PropertyOffset_ReverseZCenter;

	internal static int __PropertyOffset_DisableGlobalGITransition;

	internal static int __PropertyOffset_DisableSkyBlendingSkip;

	internal static int __PropertyOffset_bLockSceneLightVerticalAngle;

	internal static int __PropertyOffset_SceneLightVerticalAngleRange;

	internal static int __PropertyOffset_ForbidWeatherWhenTakeOver;

	internal static int __PropertyOffset_ForbidWeatherThreshold;

	public unsafe bool UseOnlyOverrideProperty
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseOnlyOverrideProperty);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseOnlyOverrideProperty) = value;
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

	public unsafe bool UseFixedTime
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseFixedTime);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseFixedTime) = value;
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

	public unsafe bool UseFixedSunAngle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseFixedSunAngle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseFixedSunAngle) = value;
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

	public unsafe bool IsReversed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsReversed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsReversed) = value;
		}
	}

	public unsafe float ReverseZCenter
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ReverseZCenter);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ReverseZCenter) = value;
		}
	}

	public unsafe bool DisableGlobalGITransition
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DisableGlobalGITransition);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DisableGlobalGITransition) = value;
		}
	}

	public unsafe bool DisableSkyBlendingSkip
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DisableSkyBlendingSkip);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DisableSkyBlendingSkip) = value;
		}
	}

	public unsafe bool bLockSceneLightVerticalAngle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLockSceneLightVerticalAngle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLockSceneLightVerticalAngle) = value;
		}
	}

	public unsafe FVector2D SceneLightVerticalAngleRange
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_SceneLightVerticalAngleRange);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_SceneLightVerticalAngleRange) = value;
		}
	}

	public unsafe bool ForbidWeatherWhenTakeOver
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForbidWeatherWhenTakeOver);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForbidWeatherWhenTakeOver) = value;
		}
	}

	public unsafe float ForbidWeatherThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ForbidWeatherThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ForbidWeatherThreshold) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroWeatherDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroWeatherDataAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroWeatherDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroWeatherDataAsset");
	}

	protected UKuroWeatherDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
