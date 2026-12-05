using AkiClient.Game.Aki.Data.Fight.Struct;

public class LockOnConfig
{
	public bool IsOpened;

	public double Distance;

	public double UpDistance;

	public double DownDistance;

	public LockOnConfig(SLockOnConfig config)
	{
		IsOpened = config.IsOpened;
		Distance = config.Distance;
		UpDistance = config.UpDistance;
		DownDistance = config.DownDistance;
	}
}
