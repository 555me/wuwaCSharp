namespace CSharpScript.Game.LevelGamePlay.StaticScene;

public class DefaultLevelSequencePlayParam
{
	public readonly int MaxDelayUpdateFrame = 4;

	public Rotator InitPlayerRotator = Rotator.Create();

	public Vector InitPlayerFloorLocation = Vector.Create();

	public int DelayUpdateFrame;

	public float PlayedTime;

	public float TimeLength;

	public bool HasLastFrameFloorLocationZ;

	public double LastFrameFloorLocationZ;

	public float InTime { get; set; }

	public float OutTime { get; set; }

	public float SmoothFactor { get; set; }

	public float SmoothDelta { get; set; }

	public BindTargetSetting BindSetting { get; set; }

	public FollowTargetSetting FollowSetting { get; set; }

	public BaseActorComponent Target { get; set; }

	public DefaultLevelSequencePlayParam(float inTime, float outTime, float smoothFactor, float smoothDelta, BindTargetSetting bindSetting, FollowTargetSetting followSetting, BaseActorComponent target)
	{
		InTime = inTime;
		OutTime = outTime;
		SmoothFactor = smoothFactor;
		SmoothDelta = smoothDelta;
		BindSetting = bindSetting;
		FollowSetting = followSetting;
		Target = target;
	}
}
