using System;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Player.Component;

public class FlashLightConfig
{
	public Transform RelativeTrans = Transform.Create();

	public float Intensity;

	public float AttenuationRadius;

	public float InnerConeAngle;

	public float OuterConeAngle;

	public float SpecularScale;

	public float LightFalloffExponent;

	public float VolumetricScatteringIntensity;

	public FLinearColor LightColor = new FLinearColor();

	public float ToonPointLightFallOff;

	public float ToonDistanceBlendIntensity;

	public float ToonIntensity;

	public int ToonLightingPriority;

	public float ToonShadowColorIntensity;

	public float ToonRealTimeShadowIntensity;

	public FLinearColor LightToonColor = new FLinearColor();

	public UTextureLightProfile? IESTexture;

	public bool IsUseCameraPitch;

	public bool IsUsePitchLerp;

	public float MinTurnSpeed;

	public float MaxTurnSpeed;

	public float LerpBeginDeg;

	public float LerpPow;

	public UCurveFloat? LerpCurve;

	public void Init(BP_FlashLightConfig_C asset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Transform relativeTrans = RelativeTrans;
		FTransform relativeTrans2 = asset.RelativeTrans;
		relativeTrans.FromUeTransform(ref relativeTrans2);
		Intensity = asset.Intensity;
		AttenuationRadius = asset.AttenuationRadius;
		InnerConeAngle = asset.InnerConeAngle;
		OuterConeAngle = asset.OuterConeAngle;
		SpecularScale = asset.SpecularScale;
		LightFalloffExponent = asset.LightFalloffExponent;
		VolumetricScatteringIntensity = asset.VolumetricScatteringIntensity;
		LightColor = asset.LightColor;
		ToonRealTimeShadowIntensity = asset.ToonRealTimeShadowIntensity;
		ToonPointLightFallOff = asset.ToonPointLightFallOff;
		ToonDistanceBlendIntensity = asset.ToonDistanceBlendIntensity;
		ToonIntensity = asset.ToonIntensity;
		ToonLightingPriority = asset.ToonLightingPriority;
		ToonShadowColorIntensity = asset.ToonShadowColorIntensity;
		LightToonColor = asset.LightToonColor;
		IESTexture = asset.IESTexture;
		IsUseCameraPitch = asset.UseCameraPitch;
		IsUsePitchLerp = asset.UsePitchLerp;
		MinTurnSpeed = asset.MinTurnSpeed;
		MaxTurnSpeed = asset.MaxTurnSpeed;
		LerpBeginDeg = asset.LerpBeginDeg;
		LerpPow = asset.LerpPow;
		LerpCurve = asset.LerpCurve;
	}

	public bool IsValid()
	{
		if (Intensity < 0f || AttenuationRadius < 0f)
		{
			return false;
		}
		if (MaxTurnSpeed < MinTurnSpeed || MinTurnSpeed <= 0f)
		{
			return false;
		}
		if (OuterConeAngle < InnerConeAngle || InnerConeAngle <= 0f)
		{
			return false;
		}
		if (IsUsePitchLerp && LerpCurve == null && LerpPow == 0f)
		{
			return false;
		}
		return true;
	}

	public float GetLerpDegAlpha(float inAlpha)
	{
		float num = MathUtils.Instance.Clamp(inAlpha, 0f, 1f);
		UCurveFloat? lerpCurve = LerpCurve;
		if (lerpCurve != null && ((UnrealObject)lerpCurve).IsValid())
		{
			return MathUtils.Instance.Clamp(LerpCurve.GetFloatValue(num), 0f, 1f);
		}
		return (float)Math.Pow(num, LerpPow);
	}

	public FlashLightConfig()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
