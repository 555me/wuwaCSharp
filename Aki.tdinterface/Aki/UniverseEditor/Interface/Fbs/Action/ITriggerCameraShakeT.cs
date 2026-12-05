namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITriggerCameraShakeT
{
	public TCameraShakeConfigUnion CameraShakeConfig { get; set; }

	public string CameraShakeBp { get; set; }

	public ITriggerCameraShakeT()
	{
		CameraShakeConfig = null;
		CameraShakeBp = null;
	}
}
