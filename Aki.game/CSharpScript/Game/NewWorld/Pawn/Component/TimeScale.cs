using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Pawn.Component;

public class TimeScale(double startTime, double endTime, int priority, float timeDilation, UCurveFloat? timeCurveFloat, float duration, int id, ETimeScaleSourceType sourceType, ETimeScaleSourceGroup sourceTypeGroup, bool needAddSceneItemTag = false, bool immuneSelfCenter = false)
{
	public readonly double StartTime = startTime;

	public readonly double EndTime = endTime;

	public readonly int Priority = priority;

	public readonly float TimeDilation = timeDilation;

	public readonly UCurveFloat? TimeCurveFloat = timeCurveFloat;

	public readonly float Duration = duration;

	public readonly int Id = id;

	public readonly ETimeScaleSourceType SourceType = sourceType;

	public readonly ETimeScaleSourceGroup SourceTypeGroup = sourceTypeGroup;

	public readonly bool NeedAddSceneItemTag = needAddSceneItemTag;

	public readonly bool ImmuneSelfCenter = immuneSelfCenter;

	public bool MarkDelete;

	private double? CurveTimeRangeMinInternal;

	private double? CurveTimeRangeMaxInternal;

	private double? CurveValueRangeMinInternal;

	private double? CurveValueRangeMaxInternal;

	public double CurveTimeRangeMin
	{
		get
		{
			if (!CurveTimeRangeMinInternal.HasValue)
			{
				ReadCurveTimeRange();
			}
			return CurveTimeRangeMinInternal ?? double.NegativeInfinity;
		}
	}

	public double CurveTimeRangeMax
	{
		get
		{
			if (!CurveTimeRangeMaxInternal.HasValue)
			{
				ReadCurveTimeRange();
			}
			return CurveTimeRangeMaxInternal ?? double.PositiveInfinity;
		}
	}

	private double CurveValueRangeMin
	{
		get
		{
			if (!CurveValueRangeMinInternal.HasValue)
			{
				ReadCurveValueRange();
			}
			return CurveValueRangeMinInternal ?? double.NegativeInfinity;
		}
	}

	private double CurveValueRangeMax
	{
		get
		{
			if (!CurveValueRangeMaxInternal.HasValue)
			{
				ReadCurveValueRange();
			}
			return CurveValueRangeMaxInternal ?? double.PositiveInfinity;
		}
	}

	private void ReadCurveTimeRange()
	{
		float num = 0f;
		float num2 = 0f;
		((UCurveBase)TimeCurveFloat).GetTimeRange(ref num, ref num2);
		CurveTimeRangeMinInternal = num;
		CurveTimeRangeMaxInternal = num2;
	}

	private void ReadCurveValueRange()
	{
		float num = 0f;
		float num2 = 0f;
		((UCurveBase)TimeCurveFloat).GetValueRange(ref num, ref num2);
		CurveValueRangeMinInternal = num;
		CurveValueRangeMaxInternal = num2;
	}

	public double GetCurrentTime()
	{
		if (!ImmuneSelfCenter)
		{
			return Time.Instance.WorldTimeSeconds;
		}
		return Time.Instance.PlayerWorldTimeSeconds;
	}

	public float CalculateTimeScale()
	{
		if (TimeCurveFloat != null)
		{
			double curveTimeRangeMin = CurveTimeRangeMin;
			double curveTimeRangeMax = CurveTimeRangeMax;
			double num = (GetCurrentTime() - StartTime) / (double)Duration;
			double num2 = MathUtils.Instance.RangeClamp(num, 0.0, 1.0, curveTimeRangeMin, curveTimeRangeMax);
			float floatValue = TimeCurveFloat.GetFloatValue((float)num2);
			double num3 = MathUtils.Instance.RangeClamp((double)floatValue, CurveValueRangeMin, CurveValueRangeMax, 0.0, 1.0);
			return (float)(1.0 - num3 * (double)(1f - TimeDilation));
		}
		return TimeDilation;
	}
}
