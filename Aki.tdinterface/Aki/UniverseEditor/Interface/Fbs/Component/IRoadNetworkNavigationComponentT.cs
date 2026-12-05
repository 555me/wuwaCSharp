namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRoadNetworkNavigationComponentT
{
	public bool Disabled { get; set; }

	public bool KeepSelf { get; set; }

	public ITrafficNavigationConfigT BasicConfig { get; set; }

	public IObstacleDetectionConfigT ObstacleConfig { get; set; }

	public byte NullMask { get; set; }

	public IRoadNetworkNavigationComponentT()
	{
		Disabled = false;
		KeepSelf = false;
		BasicConfig = null;
		ObstacleConfig = null;
		NullMask = 0;
	}
}
