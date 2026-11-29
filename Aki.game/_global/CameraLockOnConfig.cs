using AkiClient.Game.Aki.Data.Fight.Struct;

public class CameraLockOnConfig
{
	public bool IsEnabled;

	public string CameraLockOnBoneName = "";

	public CameraLockOnConfig(SCameraLockOnConfig config)
	{
		IsEnabled = config.IsEnabled;
		CameraLockOnBoneName = config.CameraLockOnBoneName;
	}
}
