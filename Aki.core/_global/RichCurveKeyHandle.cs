using System;
using UnrealEngine;

public class RichCurveKeyHandle
{
	public float ArriveTangent;

	public float ArriveTangentWeight;

	public ERichCurveInterpMode InterpMode;

	public float LeaveTangent;

	public float LeaveTangentWeight;

	public ERichCurveTangentMode TangentMode;

	public ERichCurveTangentWeightMode TangentWeightMode;

	public float Time;

	public float Value;

	public RichCurveKeyHandle()
	{
	}

	public RichCurveKeyHandle(RichCurveKeyHandle? richCurveKey = null)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (richCurveKey != null)
		{
			ArriveTangent = richCurveKey.ArriveTangent;
			ArriveTangentWeight = richCurveKey.ArriveTangentWeight;
			InterpMode = richCurveKey.InterpMode;
			LeaveTangent = richCurveKey.LeaveTangent;
			LeaveTangentWeight = richCurveKey.LeaveTangentWeight;
			TangentMode = richCurveKey.TangentMode;
			TangentWeightMode = richCurveKey.TangentWeightMode;
			Time = richCurveKey.Time;
			Value = richCurveKey.Value;
		}
	}

	public RichCurveKeyHandle(Nullable richCurveKey = null)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (richCurveKey.HasValue)
		{
			FRichCurveKey value = richCurveKey.Value;
			ArriveTangent = value.ArriveTangent;
			ArriveTangentWeight = value.ArriveTangentWeight;
			InterpMode = TEnumAsByte<ERichCurveInterpMode>.op_Implicit(value.InterpMode);
			LeaveTangent = value.LeaveTangent;
			LeaveTangentWeight = value.LeaveTangentWeight;
			TangentMode = TEnumAsByte<ERichCurveTangentMode>.op_Implicit(value.TangentMode);
			TangentWeightMode = TEnumAsByte<ERichCurveTangentWeightMode>.op_Implicit(value.TangentWeightMode);
			Time = value.Time;
			Value = value.Value;
		}
	}

	public FRichCurveKey ToUeRichCurveKey()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		return new FRichCurveKey(TEnumAsByte<ERichCurveInterpMode>.op_Implicit(InterpMode), TEnumAsByte<ERichCurveTangentMode>.op_Implicit(TangentMode), TEnumAsByte<ERichCurveTangentWeightMode>.op_Implicit(TangentWeightMode), Time, Value, ArriveTangent, ArriveTangentWeight, LeaveTangent, LeaveTangentWeight);
	}
}
