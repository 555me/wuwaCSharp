using UnrealEngine;

public class CurveVectorEvaluator(UCurveVector curve) : IVectorParamEvaluator
{
	public FVector GetValue(float t)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return curve.GetVectorValue(t);
	}
}
