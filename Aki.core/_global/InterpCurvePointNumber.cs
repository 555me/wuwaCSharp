using UnrealEngine;

public class InterpCurvePointNumber : ICurvePoint<float>
{
	public EInterpCurveMode InterpMode;

	public InterpCurvePointNumber(EInterpCurveMode param)
	{
		InterpMode = param;
	}

	public InterpCurvePointNumber(EInterpCurveMode param)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		InterpMode = SplineCurve.getTsInterpCurveMode(param);
	}

	public void DeepCopy(FInterpCurvePointFloat param)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		InVal = param.InVal;
		OutVal = param.OutVal;
		ArriveTangent = param.ArriveTangent;
		LeaveTangent = param.LeaveTangent;
		InterpMode = SplineCurve.getTsInterpCurveMode(TEnumAsByte<EInterpCurveMode>.op_Implicit(param.InterpMode));
	}

	public void Clear()
	{
		InVal = 0f;
		ArriveTangent = 0f;
		LeaveTangent = 0f;
		OutVal = 0f;
	}
}
