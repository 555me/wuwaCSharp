using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraPosAndRotT
{
	public IVectorInfoT CameraOffset { get; set; }

	public IVectorInfoT CameraRotate { get; set; }

	public ICameraPosAndRotT()
	{
		CameraOffset = null;
		CameraRotate = null;
	}
}
