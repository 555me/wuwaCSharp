using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFixedCameraConfigT
{
	public float FadeInTime { get; set; }

	public float FadeOutTime { get; set; }

	public float Fov { get; set; }

	public bool IsDisableCollision { get; set; }

	public bool IsDisableDither { get; set; }

	public IVectorInfoT CenterPos { get; set; }

	public IVectorInfoT CenterRot { get; set; }

	public byte NullMask { get; set; }

	public IFixedCameraConfigT()
	{
		FadeInTime = 0f;
		FadeOutTime = 0f;
		Fov = 0f;
		IsDisableCollision = false;
		IsDisableDither = false;
		CenterPos = null;
		CenterRot = null;
		NullMask = 0;
	}
}
