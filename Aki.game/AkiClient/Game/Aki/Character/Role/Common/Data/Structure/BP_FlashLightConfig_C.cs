using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.Common.Data.Structure;

[UnrealObjectPath("/Game/Aki/Character/Role/Common/Data/Structure/BP_FlashLightConfig.BP_FlashLightConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_FlashLightConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/Data/Structure/BP_FlashLightConfig.BP_FlashLightConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RelativeTrans;

	internal static int __PropertyOffset_Intensity;

	internal static int __PropertyOffset_AttenuationRadius;

	internal static int __PropertyOffset_InnerConeAngle;

	internal static int __PropertyOffset_OuterConeAngle;

	internal static int __PropertyOffset_SpecularScale;

	internal static int __PropertyOffset_LightColor;

	internal static int __PropertyOffset_UseCameraPitch;

	internal static int __PropertyOffset_UsePitchLerp;

	internal static int __PropertyOffset_MinTurnSpeed;

	internal static int __PropertyOffset_MaxTurnSpeed;

	internal static int __PropertyOffset_LerpBeginDeg;

	internal static int __PropertyOffset_LerpPow;

	internal static int __PropertyOffset_LerpCurve;

	internal static int __PropertyOffset_ToonIntensity;

	internal static int __PropertyOffset_ToonShadowColorIntensity;

	internal static int __PropertyOffset_ToonRealTimeShadowIntensity;

	internal static int __PropertyOffset_LightToonColor;

	internal static int __PropertyOffset_ToonPointLightFallOff;

	internal static int __PropertyOffset_ToonDistanceBlendIntensity;

	internal static int __PropertyOffset_ToonLightingPriority;

	internal static int __PropertyOffset_LightFalloffExponent;

	internal static int __PropertyOffset_IESTexture;

	internal static int __PropertyOffset_VolumetricScatteringIntensity;

	public unsafe FTransform RelativeTrans
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeTrans));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeTrans), value);
		}
	}

	public unsafe float Intensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Intensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Intensity) = value;
		}
	}

	public unsafe float AttenuationRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttenuationRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttenuationRadius) = value;
		}
	}

	public unsafe float InnerConeAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InnerConeAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InnerConeAngle) = value;
		}
	}

	public unsafe float OuterConeAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OuterConeAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OuterConeAngle) = value;
		}
	}

	public unsafe float SpecularScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecularScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecularScale) = value;
		}
	}

	public unsafe FLinearColor LightColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightColor), value);
		}
	}

	public unsafe bool UseCameraPitch
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseCameraPitch);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseCameraPitch) = value;
		}
	}

	public unsafe bool UsePitchLerp
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UsePitchLerp);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UsePitchLerp) = value;
		}
	}

	public unsafe float MinTurnSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinTurnSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinTurnSpeed) = value;
		}
	}

	public unsafe float MaxTurnSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxTurnSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxTurnSpeed) = value;
		}
	}

	public unsafe float LerpBeginDeg
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpBeginDeg);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpBeginDeg) = value;
		}
	}

	public unsafe float LerpPow
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpPow);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpPow) = value;
		}
	}

	public unsafe UCurveFloat? LerpCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float ToonIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonIntensity) = value;
		}
	}

	public unsafe float ToonShadowColorIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonShadowColorIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonShadowColorIntensity) = value;
		}
	}

	public unsafe float ToonRealTimeShadowIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonRealTimeShadowIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonRealTimeShadowIntensity) = value;
		}
	}

	public unsafe FLinearColor LightToonColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightToonColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightToonColor), value);
		}
	}

	public unsafe float ToonPointLightFallOff
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonPointLightFallOff);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonPointLightFallOff) = value;
		}
	}

	public unsafe float ToonDistanceBlendIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonDistanceBlendIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonDistanceBlendIntensity) = value;
		}
	}

	public unsafe int ToonLightingPriority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonLightingPriority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonLightingPriority) = value;
		}
	}

	public unsafe float LightFalloffExponent
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightFalloffExponent);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightFalloffExponent) = value;
		}
	}

	public unsafe UTextureLightProfile? IESTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureLightProfile>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IESTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IESTexture), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float VolumetricScatteringIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumetricScatteringIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumetricScatteringIntensity) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/Common/Data/Structure/BP_FlashLightConfig.BP_FlashLightConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_FlashLightConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_FlashLightConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_FlashLightConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
