using Aki.Config;

public class AiSenseObject
{
	public readonly bool WithAngleHorizontal;

	public readonly bool WithAngleVertical;

	private readonly float SquaredDisMin;

	private readonly float SquaredDisMax;

	private readonly float SquaredWalkSenseRate;

	private readonly float SquaredAirSenseRate;

	public readonly AiSense AiSense;

	private const float MINUS_HALF = -180f;

	private const float MINUS_QUATER = -90f;

	public AiSenseObject(AiSense aiSense)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		AiSense = aiSense;
		FloatRange value = AiSense.HorizontalAngle.Value;
		int withAngleHorizontal;
		if (!(value.Min > -180f))
		{
			value = AiSense.HorizontalAngle.Value;
			withAngleHorizontal = ((value.Max < 180f) ? 1 : 0);
		}
		else
		{
			withAngleHorizontal = 1;
		}
		WithAngleHorizontal = (byte)withAngleHorizontal != 0;
		value = AiSense.VerticalAngle.Value;
		int withAngleVertical;
		if (!(value.Min > -90f))
		{
			value = AiSense.VerticalAngle.Value;
			withAngleVertical = ((value.Max < 90f) ? 1 : 0);
		}
		else
		{
			withAngleVertical = 1;
		}
		WithAngleVertical = (byte)withAngleVertical != 0;
		value = AiSense.SenseDistanceRange.Value;
		float min = value.Min;
		value = AiSense.SenseDistanceRange.Value;
		SquaredDisMin = min * value.Min;
		value = AiSense.SenseDistanceRange.Value;
		float max = value.Max;
		value = AiSense.SenseDistanceRange.Value;
		SquaredDisMax = max * value.Max;
		SquaredWalkSenseRate = AiSense.WalkSenseRate * AiSense.WalkSenseRate;
		SquaredAirSenseRate = AiSense.AirSenseRate * AiSense.AirSenseRate;
	}

	public bool InArea(double squaredDist, float angleHorizontal, float angleVertical, ECharPositionState positionState, ECharMoveState moveState, bool inSenseBefore)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		AiSense aiSense;
		if (WithAngleHorizontal)
		{
			MathUtils instance = MathUtils.Instance;
			double num = angleHorizontal;
			aiSense = AiSense;
			if (!instance.InRange(num, aiSense.HorizontalAngle.Value))
			{
				return false;
			}
		}
		if (WithAngleVertical)
		{
			MathUtils instance2 = MathUtils.Instance;
			double num2 = angleVertical;
			aiSense = AiSense;
			if (!instance2.InRange(num2, aiSense.VerticalAngle.Value))
			{
				return false;
			}
		}
		double num3 = squaredDist;
		if (positionState == ECharPositionState.Ground)
		{
			if (moveState == ECharMoveState.Other || moveState == ECharMoveState.Stand || moveState == ECharMoveState.Walk || moveState == ECharMoveState.WalkStop)
			{
				num3 /= (double)SquaredWalkSenseRate;
			}
		}
		else if (moveState == ECharMoveState.Glide)
		{
			num3 /= (double)SquaredAirSenseRate;
		}
		if (inSenseBefore ? (num3 > (double)SquaredDisMax) : (num3 > (double)SquaredDisMin))
		{
			return false;
		}
		return true;
	}
}
