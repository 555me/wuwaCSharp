namespace CSharpScript.Game.LevelGamePlay.StaticScene;

public class FollowTargetSetting
{
	public bool IsFollowTarget { get; set; }

	public bool IsFollowTargetPitch { get; set; }

	public float PitchFollowSpeed { get; set; }

	public bool IsFollowTargetYaw { get; set; }

	public float YawFollowSpeed { get; set; }

	public bool IsFollowTargetAngle { get; set; }

	public float AngleFollowSpeed { get; set; }

	public FollowTargetSetting(bool isFollowTarget, bool isFollowTargetPitch, float pitchFollowSpeed, bool isFollowTargetYaw, float yawFollowSpeed, bool isFollowTargetAngle, float angleFollowSpeed)
	{
		IsFollowTarget = isFollowTarget;
		IsFollowTargetPitch = isFollowTargetPitch;
		PitchFollowSpeed = pitchFollowSpeed;
		IsFollowTargetYaw = isFollowTargetYaw;
		YawFollowSpeed = yawFollowSpeed;
		IsFollowTargetAngle = isFollowTargetAngle;
		AngleFollowSpeed = angleFollowSpeed;
	}
}
