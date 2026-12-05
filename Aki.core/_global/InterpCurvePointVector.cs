using UnrealEngine;

public class InterpCurvePointVector : ICurvePoint<Vector>
{
	public EInterpCurveMode InterpMode;

	public InterpCurvePointVector(EInterpCurveMode param)
	{
		InterpMode = param;
	}

	public InterpCurvePointVector(EInterpCurveMode param)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		InterpMode = SplineCurve.getTsInterpCurveMode(param);
	}

	public void DeepCopy(InterpCurvePointVector param)
	{
		InVal = param.InVal;
		OutVal.DeepCopy(param.OutVal);
		ArriveTangent.DeepCopy(param.ArriveTangent);
		LeaveTangent.DeepCopy(param.LeaveTangent);
		InterpMode = param.InterpMode;
	}

	public void DeepCopy(FInterpCurvePointVector param)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		InVal = param.InVal;
		OutVal.DeepCopy(FVectorDouble.op_Implicit(ref param.OutVal));
		ArriveTangent.DeepCopy(FVectorDouble.op_Implicit(ref param.ArriveTangent));
		LeaveTangent.DeepCopy(FVectorDouble.op_Implicit(ref param.LeaveTangent));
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
