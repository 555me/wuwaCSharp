namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFocusObjectCameraConfigT
{
	public ICameraParamsT CameraConfig { get; set; }

	public float BlendInTime { get; set; }

	public byte NullMask { get; set; }

	public IFocusObjectCameraConfigT()
	{
		CameraConfig = null;
		BlendInTime = 0f;
		NullMask = 0;
	}
}
