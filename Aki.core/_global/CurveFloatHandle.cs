using System;
using System.Collections.Generic;
using UnrealEngine;

public class CurveFloatHandle
{
	public bool IsEventCurve;

	public List<RichCurveKeyHandle> FloatCurveKeys = new List<RichCurveKeyHandle>();

	public float FloatCurveDefaultValue = float.MaxValue;

	public ERichCurveExtrapolation FloatCurvePostInfinityExtrap = (ERichCurveExtrapolation)4;

	public ERichCurveExtrapolation FloatCurvePreInfinityExtrap = (ERichCurveExtrapolation)4;

	public CurveFloatHandle(UCurveFloat? curveFloat = null)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (curveFloat != null)
		{
			IsEventCurve = curveFloat.bIsEventCurve;
			for (int i = 0; i < curveFloat.FloatCurve.Keys.Num(); i++)
			{
				FRichCurveKey value = curveFloat.FloatCurve.Keys.Get(i);
				FloatCurveKeys.Add(new RichCurveKeyHandle(value));
			}
			FloatCurveDefaultValue = ((FRealCurve)curveFloat.FloatCurve).DefaultValue;
			FloatCurvePostInfinityExtrap = TEnumAsByte<ERichCurveExtrapolation>.op_Implicit(((FRealCurve)curveFloat.FloatCurve).PostInfinityExtrap);
			FloatCurvePreInfinityExtrap = TEnumAsByte<ERichCurveExtrapolation>.op_Implicit(((FRealCurve)curveFloat.FloatCurve).PreInfinityExtrap);
		}
	}

	public void MapRangeClampedTimeAndValue(float oldTimeMin, float oldTimeMax, float newTimeMin, float newTimeMax, float oldValueMin, float oldValueMax, float newValueMin, float newValueMax)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Invalid comparison between Unknown and I4
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Invalid comparison between Unknown and I4
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Invalid comparison between Unknown and I4
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		float num = (newValueMax - newValueMin) / (oldValueMax - oldValueMin);
		float num2 = (newTimeMax - newTimeMin) / (oldTimeMax - oldTimeMin);
		float num3 = num / num2;
		foreach (RichCurveKeyHandle floatCurveKey in FloatCurveKeys)
		{
			floatCurveKey.Time = MathUtils.Instance.RangeClamp(floatCurveKey.Time, oldTimeMin, oldTimeMax, newTimeMin, newTimeMax);
			floatCurveKey.Value = MathUtils.Instance.RangeClamp(floatCurveKey.Value, oldValueMin, oldValueMax, newValueMin, newValueMax);
			if (floatCurveKey.Time == newTimeMin)
			{
				floatCurveKey.ArriveTangent = 0f;
				floatCurveKey.ArriveTangentWeight = 0f;
				if ((int)floatCurveKey.TangentWeightMode == 3)
				{
					floatCurveKey.TangentWeightMode = (ERichCurveTangentWeightMode)2;
				}
				else if ((int)floatCurveKey.TangentWeightMode == 1)
				{
					floatCurveKey.TangentWeightMode = (ERichCurveTangentWeightMode)0;
				}
			}
			else
			{
				if ((int)floatCurveKey.TangentWeightMode != 0 && (int)floatCurveKey.TangentWeightMode != 2)
				{
					float num4 = (float)Math.Atan(floatCurveKey.ArriveTangent);
					float value = (float)Math.Cos(num4) * floatCurveKey.ArriveTangentWeight;
					float value2 = (float)Math.Sin(num4) * floatCurveKey.ArriveTangentWeight;
					float num5 = MathUtils.Instance.Lerp(newTimeMin, newTimeMax, MathUtils.Instance.GetRangePct(oldTimeMin, oldTimeMax, value));
					float num6 = MathUtils.Instance.Lerp(newValueMin, newValueMax, MathUtils.Instance.GetRangePct(oldValueMin, oldValueMax, value2));
					floatCurveKey.ArriveTangentWeight = (float)Math.Sqrt(num5 * num5 + num6 * num6);
				}
				floatCurveKey.ArriveTangent *= num3;
			}
			if (floatCurveKey.Time == newTimeMax)
			{
				floatCurveKey.LeaveTangent = 0f;
				floatCurveKey.LeaveTangentWeight = 0f;
				if ((int)floatCurveKey.TangentWeightMode == 3)
				{
					floatCurveKey.TangentWeightMode = (ERichCurveTangentWeightMode)1;
				}
				else if ((int)floatCurveKey.TangentWeightMode == 2)
				{
					floatCurveKey.TangentWeightMode = (ERichCurveTangentWeightMode)0;
				}
				continue;
			}
			if ((int)floatCurveKey.TangentWeightMode != 0 && (int)floatCurveKey.TangentWeightMode != 1)
			{
				float num7 = (float)Math.Atan(floatCurveKey.LeaveTangent);
				float value3 = (float)Math.Cos(num7) * floatCurveKey.LeaveTangentWeight;
				float value4 = (float)Math.Sin(num7) * floatCurveKey.LeaveTangentWeight;
				float num8 = MathUtils.Instance.Lerp(newTimeMin, newTimeMax, MathUtils.Instance.GetRangePct(oldTimeMin, oldTimeMax, value3));
				float num9 = MathUtils.Instance.Lerp(newValueMin, newValueMax, MathUtils.Instance.GetRangePct(oldValueMin, oldValueMax, value4));
				floatCurveKey.LeaveTangentWeight = (float)Math.Sqrt(num8 * num8 + num9 * num9);
			}
			floatCurveKey.LeaveTangent *= num3;
		}
	}

	public void AddKey(RichCurveKeyHandle dataKey)
	{
		AddKeyInternal(dataKey);
	}

	public void AddKey(FRichCurveKey ueDataKey)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		RichCurveKeyHandle dataKey = new RichCurveKeyHandle(ueDataKey);
		AddKeyInternal(dataKey);
	}

	public void AddKey(float time, float? value, Nullable interpMode = null)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		RichCurveKeyHandle richCurveKeyHandle = new RichCurveKeyHandle();
		richCurveKeyHandle.Time = time;
		richCurveKeyHandle.Value = value.GetValueOrDefault();
		if (interpMode.HasValue)
		{
			richCurveKeyHandle.InterpMode = interpMode.Value;
		}
		AddKeyInternal(richCurveKeyHandle);
	}

	private void AddKeyInternal(RichCurveKeyHandle dataKey)
	{
		int num = -1;
		for (int i = 0; i < FloatCurveKeys.Count; i++)
		{
			if (FloatCurveKeys[i].Time > dataKey.Time)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			FloatCurveKeys.Add(dataKey);
		}
		else
		{
			FloatCurveKeys.Insert(num, dataKey);
		}
	}

	public UCurveFloat ToUeCurveFloat()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		UCurveFloat val = new UCurveFloat();
		FRichCurve floatCurve = val.FloatCurve;
		val.bIsEventCurve = IsEventCurve;
		floatCurve.Keys.Empty(true);
		foreach (RichCurveKeyHandle floatCurveKey in FloatCurveKeys)
		{
			floatCurve.Keys.Add(floatCurveKey.ToUeRichCurveKey());
		}
		((FRealCurve)floatCurve).DefaultValue = FloatCurveDefaultValue;
		((FRealCurve)floatCurve).PostInfinityExtrap = TEnumAsByte<ERichCurveExtrapolation>.op_Implicit(FloatCurvePostInfinityExtrap);
		((FRealCurve)floatCurve).PreInfinityExtrap = TEnumAsByte<ERichCurveExtrapolation>.op_Implicit(FloatCurvePreInfinityExtrap);
		val.FloatCurve = floatCurve;
		return val;
	}
}
