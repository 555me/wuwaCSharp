using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IShowcaseFullViewCameraConfigT
{
	public float Fov { get; set; }

	public IPosAndRotT PosAndRot { get; set; }

	public IShowcaseFullViewCameraConfigT()
	{
		Fov = 0f;
		PosAndRot = null;
	}
}
