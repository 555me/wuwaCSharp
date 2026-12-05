using AkiClient.Game.Aki.Data.Level.KeepFollowing;

public class FollowingRotatorParams
{
	public float RotatorSpeed = 360f;

	public float ToleranceRotatorAngle = 10f;

	public float MaxRotatorDuration = 400f;

	public FollowingRotatorParams(BP_KeepFollowingConfig_C? data = null)
	{
		if (data != null)
		{
			ToleranceRotatorAngle = data.转向角度容差;
			MaxRotatorDuration = data.最大转向持续时间;
			RotatorSpeed = data.转向速度;
		}
	}
}
