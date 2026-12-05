using System;
using UnrealEngine;

public class VelocityAddition
{
	public float ElapsedTime;

	public float Duration;

	public Nullable Velocity;

	public UCurveFloat? CurveFloat;

	public int MovementMode;

	public EVelocityCurveType VelocityCurveType;

	public float VelocityCurveMin;

	public float VelocityCurveMax;

	public float VelocityCurveFunc(float delta)
	{
		float num = delta;
		switch (VelocityCurveType)
		{
		case EVelocityCurveType.Convex:
			num = (float)MathUtils.Instance.BlendEaseIn((double)VelocityCurveMax, (double)VelocityCurveMin, delta, 2.0);
			break;
		case EVelocityCurveType.Concave:
			num = (float)MathUtils.Instance.BlendEaseIn((double)VelocityCurveMin, (double)VelocityCurveMax, delta - 1f, 2.0);
			break;
		case EVelocityCurveType.LinearityDown:
			num = VelocityCurveMax + (VelocityCurveMin - VelocityCurveMax) * delta;
			break;
		}
		return MathUtils.Instance.Clamp(num, 0f, 1f);
	}

	public VelocityAddition(float duration, FVectorDouble velocity, UCurveFloat? curveFloat, int movementMode, EVelocityCurveType velocityCurveType, float velocityCurveMin, float velocityCurveMax)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		ElapsedTime = 0f;
		Duration = duration;
		Velocity = velocity;
		CurveFloat = curveFloat;
		MovementMode = movementMode;
		VelocityCurveType = velocityCurveType;
		VelocityCurveMin = velocityCurveMin;
		VelocityCurveMax = velocityCurveMax;
	}
}
