public class MoveStateInfo
{
	public double ElapsedTime;

	public double TimeRatio;

	public double PathRatio;

	public int PathDeltaSign = 1;

	public bool IsFinish;

	public MoveStateInfo DeepCopy()
	{
		return new MoveStateInfo
		{
			TimeRatio = TimeRatio,
			PathRatio = PathRatio,
			PathDeltaSign = PathDeltaSign,
			IsFinish = IsFinish,
			ElapsedTime = ElapsedTime
		};
	}
}
