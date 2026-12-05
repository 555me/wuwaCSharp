using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourRankData
{
	public string ShowTimeString = "";

	public string Name;

	public float Time;

	public float[] LapTime;

	public bool IsOwn;

	public MotorParkourRankData(string name, float time, float[]? lapTime, bool isOwn = false)
	{
		Name = name;
		Time = time;
		LapTime = lapTime ?? Array.Empty<float>();
		IsOwn = isOwn;
	}

	public void UpdateShowTimeString(int lap, float playerTime, bool isNeedShowGap)
	{
		float num = LapTime[lap - 1];
		if (!isNeedShowGap)
		{
			ShowTimeString = TimeUtil.Instance.GetRemainTimeDataFormat5((double)num * TimeUtil.Instance.Millisecond);
			return;
		}
		double floatPointFloor = MathUtils.Instance.GetFloatPointFloor((double)Math.Abs(playerTime - num) * TimeUtil.Instance.Millisecond, 2);
		if (playerTime > num)
		{
			ShowTimeString = $"-{floatPointFloor}s";
		}
		else
		{
			ShowTimeString = $"+{floatPointFloor}s";
		}
	}
}
