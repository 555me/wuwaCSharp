namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public struct FollowAxisConfig
{
	public double EdgeMin;

	public double EdgeMax;

	public double DeadZoneMin;

	public double DeadZoneMax;

	public double Speed;

	public void SetConfig(double edgeMin, double edgeMax, double deadZoneMin, double deadZoneMax, double speed)
	{
		EdgeMin = edgeMin;
		EdgeMax = edgeMax;
		DeadZoneMin = deadZoneMin;
		DeadZoneMax = deadZoneMax;
		Speed = speed;
	}

	public void CopyConfig(FollowAxisConfig config)
	{
		EdgeMin = config.EdgeMin;
		EdgeMax = config.EdgeMax;
		DeadZoneMin = config.DeadZoneMin;
		DeadZoneMax = config.DeadZoneMax;
		Speed = config.Speed;
	}
}
