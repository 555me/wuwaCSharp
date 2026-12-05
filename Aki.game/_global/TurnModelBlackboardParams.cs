internal class TurnModelBlackboardParams
{
	public float TotalDuration;

	public Rotator TurnModel = Rotator.Create();

	public Quat TurnModelQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public float RunTime;
}
