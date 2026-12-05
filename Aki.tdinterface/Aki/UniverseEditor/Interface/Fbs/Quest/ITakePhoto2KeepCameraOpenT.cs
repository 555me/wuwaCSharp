namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2KeepCameraOpenT
{
	public ETakePhoto2SuccessCameraBehavior Type { get; set; }

	public ITakePhoto2KeepCameraOpenT()
	{
		Type = ETakePhoto2SuccessCameraBehavior.KeepOpen;
	}
}
