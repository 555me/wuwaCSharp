namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntityControlConfigT
{
	public bool IsControlPlayer { get; set; }

	public bool HideSkipButton { get; set; }

	public EEntityControlCameraMode CameraMode { get; set; }

	public byte NullMask { get; set; }

	public IEntityControlConfigT()
	{
		IsControlPlayer = false;
		HideSkipButton = false;
		CameraMode = EEntityControlCameraMode.UseSequenceCamera;
		NullMask = 0;
	}
}
