using Aki.Config;

public class AiPatrolConfig
{
	public int Id;

	public bool CirclePatrol;

	public int SplineEntityId;

	public bool IsNavigation;

	public int StartIndex;

	public float LimitNpcDistance;

	public float TurnSpeed;

	public bool Loop;

	public float EndDistance;

	public float Sampling;

	public bool ContainZ;

	public bool IsInverse;

	public int Times;

	public void Init(AiPatrol config)
	{
		Id = config.Id;
		CirclePatrol = config.CirclePatrol;
		IsNavigation = config.IsNavigation;
		StartIndex = config.StartIndex;
		LimitNpcDistance = config.LimitNpcDistance;
		TurnSpeed = config.TurnSpeed;
		Loop = config.Loop;
		EndDistance = config.EndDistance;
		Sampling = config.Sampling;
		ContainZ = config.ContainZ;
	}
}
