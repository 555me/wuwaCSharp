using System;

public class PlayDrivingSoundOnReachSpeed : KeepDrivingInfo
{
	protected double[] SpeedRange = new double[2];

	protected float CoolDown;

	protected float LastSpeed;

	protected double LastTime;

	public PlayDrivingSoundOnReachSpeed(double[] speed, float cd, Func<bool>? condition, Action action)
	{
		SpeedRange = speed;
		CoolDown = cd;
		CheckCondition = condition;
		RunAction = action;
	}

	public override bool UpdateDrivingInfo(float delta, VehicleMoveComponent moveComp)
	{
		bool num = !MathUtils.Instance.InRangeArray((double)LastSpeed, SpeedRange) && MathUtils.Instance.InRangeArray((double)moveComp.Speed, SpeedRange);
		LastSpeed = moveComp.Speed;
		if (num && Math.Abs(TimerSystem.Instance.Now - LastTime) > (double)CoolDown)
		{
			LastTime = TimerSystem.Instance.Now;
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return $"速度每次进入区间[{SpeedRange[0]},{SpeedRange[1]}]内,触发事件,冷却时间{CoolDown}毫秒";
	}
}
