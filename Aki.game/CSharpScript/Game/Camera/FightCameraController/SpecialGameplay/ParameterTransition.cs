using System;
using AkiClient.Game.Aki.Data.Camera.DynamicCamera;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class ParameterTransition
{
	public float Duration;

	public CurveBase Curve = (CurveBase)(object)CurveUtils.DefaultLinear;

	public bool UseAbsoluteValue;

	public UCurveFloat? AbsoluteCurve;

	public void SetConfig(SCameraParameterTransition config)
	{
		if (config.Enabled)
		{
			Duration = config.Duration;
			Curve = CurveUtils.CreateCurveByStruct(config.Curve);
			AbsoluteCurve = config.AbsoluteCurve;
			int useAbsoluteValue;
			if (config.UseAbsoluteValue)
			{
				UCurveFloat? absoluteCurve = AbsoluteCurve;
				useAbsoluteValue = ((absoluteCurve != null && ((UnrealObject)absoluteCurve).IsValid()) ? 1 : 0);
			}
			else
			{
				useAbsoluteValue = 0;
			}
			UseAbsoluteValue = (byte)useAbsoluteValue != 0;
		}
	}

	public float GetAlpha(float elapsedTime)
	{
		if (MathUtils.Instance.IsNearlyEqual((double)Duration, 0.0, (double?)null))
		{
			return 1f;
		}
		if (!(elapsedTime >= Duration))
		{
			return Curve.GetCurrentValue(elapsedTime / Duration);
		}
		return 1f;
	}

	public float GetValue(float start, float target, float elapsedTime)
	{
		if (UseAbsoluteValue)
		{
			UCurveFloat? absoluteCurve = AbsoluteCurve;
			if (absoluteCurve != null && ((UnrealObject)absoluteCurve).IsValid())
			{
				return AbsoluteCurve.GetFloatValue(Math.Clamp(elapsedTime, 0f, Duration));
			}
		}
		return MathUtils.Instance.Lerp(start, target, GetAlpha(elapsedTime));
	}

	public float GetAbsoluteEndValue()
	{
		if (UseAbsoluteValue)
		{
			UCurveFloat? absoluteCurve = AbsoluteCurve;
			if (absoluteCurve != null && ((UnrealObject)absoluteCurve).IsValid())
			{
				return AbsoluteCurve.GetFloatValue(Duration);
			}
		}
		return 0f;
	}
}
