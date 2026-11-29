namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2SuccessCameraBehaviorBaseT
{
	public ETakePhoto2SuccessCameraBehavior Type { get; set; }

	public ITakePhoto2SuccessCameraBehaviorBaseT()
	{
		Type = ETakePhoto2SuccessCameraBehavior.KeepOpen;
	}
}
