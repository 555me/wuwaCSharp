using System;

public class KeepDrivingDurationAtSpeed : KeepDrivingInfo
{
	protected double[] SpeedRange = new double[2];

	protected float Duration;

	protected float CurrentDuration;

	protected float CoolDown;

	protected double LastTime;

	public KeepDrivingDurationAtSpeed(double[] speed, float duration, Func<bool>? condition = null, Action? action = null, float? cd = null)
	{
		SpeedRange = speed;
		Duration = duration;
		CoolDown = cd.GetValueOrDefault();
		CheckCondition = condition;
		RunAction = action;
	}

	public override bool UpdateDrivingInfo(float delta, VehicleMoveComponent moveComp)
	{
		if (MathUtils.Instance.InRangeArray((double)moveComp.Speed, SpeedRange))
		{
			CurrentDuration += delta;
			if (CurrentDuration > Duration)
			{
				if (Math.Abs(TimerSystem.Instance.Now - LastTime) > (double)CoolDown)
				{
					LastTime = TimerSystem.Instance.Now;
					return true;
				}
				return false;
			}
		}
		else
		{
			CurrentDuration = 0f;
		}
		return false;
	}

	public override string ToString()
	{
		return $"保持速度在区间[{SpeedRange[0]},{SpeedRange[1]}]内,持续{Duration}毫秒,冷却时间{CoolDown}毫秒";
	}
}
