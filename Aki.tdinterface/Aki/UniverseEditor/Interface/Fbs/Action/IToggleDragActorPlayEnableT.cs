namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleDragActorPlayEnableT
{
	public EToggleDragActorPlayType Type { get; set; }

	public IFixedCameraConfigT CameraConfig { get; set; }

	public string TidMainText { get; set; }

	public string TidSubText { get; set; }

	public string TidHintText { get; set; }

	public bool KeepDialog { get; set; }

	public bool DisableExit { get; set; }

	public byte NullMask { get; set; }

	public IToggleDragActorPlayEnableT()
	{
		Type = EToggleDragActorPlayType.Enable;
		CameraConfig = null;
		TidMainText = null;
		TidSubText = null;
		TidHintText = null;
		KeepDialog = false;
		DisableExit = false;
		NullMask = 0;
	}
}
