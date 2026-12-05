namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFocusObjectT
{
	public IFocusObjectRotationConfigT RotationConfig { get; set; }

	public IFocusObjectCameraConfigT CameraConfig { get; set; }

	public int LeaveIndex { get; set; }

	public byte NullMask { get; set; }

	public IFocusObjectT()
	{
		RotationConfig = null;
		CameraConfig = null;
		LeaveIndex = 0;
		NullMask = 0;
	}
}
