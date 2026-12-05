using UnrealEngine;

public class CurveFloatEvaluator(UCurveVector curve, string axis) : IModifyParamEvaluator
{
	public float GetValue(float t)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		FVector vectorValue = curve.GetVectorValue(t);
		if (!(axis == "X"))
		{
			if (!(axis == "Y"))
			{
				return vectorValue.Z;
			}
			return vectorValue.Y;
		}
		return vectorValue.X;
	}
}
