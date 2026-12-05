namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhotographCameraParamsT
{
	public IPhotographCameraTransformAbsoluteT CameraTransform { get; set; }

	public float Fov { get; set; }

	public byte NullMask { get; set; }

	public IPhotographCameraParamsT()
	{
		CameraTransform = null;
		Fov = 0f;
		NullMask = 0;
	}
}
