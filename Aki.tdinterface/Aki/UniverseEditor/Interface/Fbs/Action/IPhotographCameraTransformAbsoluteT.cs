using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhotographCameraTransformAbsoluteT
{
	public EPhotographCameraTransform Type { get; set; }

	public IVectorInfoT CameraPos { get; set; }

	public IVectorInfoT CameraRot { get; set; }

	public IPhotographCameraTransformAbsoluteT()
	{
		Type = EPhotographCameraTransform.Absolute;
		CameraPos = null;
		CameraRot = null;
	}
}
