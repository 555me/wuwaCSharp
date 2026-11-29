using UnrealEngine;

public class InterpCurvePointQuat : ICurvePoint<Quat>
{
	public EInterpCurveMode InterpMode = EInterpCurveMode.CurveAuto;

	public InterpCurvePointQuat(EInterpCurveMode param)
	{
		InterpMode = param;
	}

	public InterpCurvePointQuat(EInterpCurveMode param)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		InterpMode = SplineCurve.getTsInterpCurveMode(param);
	}

	public void DeepCopy(FInterpCurvePointQuat param)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		InVal = param.InVal;
		OutVal.DeepCopy(param.OutVal);
		ArriveTangent.DeepCopy(param.ArriveTangent);
		LeaveTangent.DeepCopy(param.LeaveTangent);
		InterpMode = SplineCurve.getTsInterpCurveMode(TEnumAsByte<EInterpCurveMode>.op_Implicit(param.InterpMode));
	}

	public void Clear()
	{
		InVal = 0f;
		ArriveTangent.Reset();
		LeaveTangent.Reset();
		OutVal.Reset();
	}
}
