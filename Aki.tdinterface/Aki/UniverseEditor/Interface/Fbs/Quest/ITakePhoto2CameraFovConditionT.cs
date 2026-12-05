namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2CameraFovConditionT
{
	public int MinFov { get; set; }

	public int MaxFov { get; set; }

	public ITakePhoto2CameraFovConditionT()
	{
		MinFov = 0;
		MaxFov = 0;
	}
}
