using System;

public class CubicBezierCurve : CurveBase
{
	private static readonly int NEWTON_ITERATIONS;

	private readonly float Ax;

	private readonly float Bx;

	private readonly float Cx = 1f;

	private readonly float Ay;

	private readonly float By;

	private readonly float Cy = 1f;

	static CubicBezierCurve()
	{
		NEWTON_ITERATIONS = 6;
	}

	public CubicBezierCurve(params float[] parameters)
	{
		float num = parameters[0];
		float num2 = parameters[1];
		float num3 = parameters[2];
		float num4 = parameters[3];
		Cx = 3f * num;
		Bx = 3f * (num3 - num) - Cx;
		Ax = 1f - Cx - Bx;
		Cy = 3f * num2;
		By = 3f * (num4 - num2) - Cy;
		Ay = 1f - Cy - By;
	}

	public override float GetCurrentValueInternal(float key)
	{
		if (key <= 0f)
		{
			return 0f;
		}
		if (key >= 1f)
		{
			return 1f;
		}
		float num = key;
		for (int i = 0; i < NEWTON_ITERATIONS; i++)
		{
			float num2 = ((Ax * num + Bx) * num + Cx) * num - key;
			if (MathUtils.Instance.IsNearlyZero(Math.Abs(num2), 0.0001))
			{
				break;
			}
			float num3 = (3f * Ax * num + 2f * Bx) * num + Cx;
			num -= num2 / num3;
		}
		return ((Ay * num + By) * num + Cy) * num;
	}
}
