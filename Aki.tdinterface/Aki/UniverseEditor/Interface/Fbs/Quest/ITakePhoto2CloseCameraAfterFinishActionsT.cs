namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2CloseCameraAfterFinishActionsT
{
	public ETakePhoto2SuccessCameraBehavior Type { get; set; }

	public ITakePhoto2CloseCameraAfterFinishActionsT()
	{
		Type = ETakePhoto2SuccessCameraBehavior.KeepOpen;
	}
}
