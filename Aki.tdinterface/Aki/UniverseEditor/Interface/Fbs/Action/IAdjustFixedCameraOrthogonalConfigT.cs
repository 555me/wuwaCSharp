using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAdjustFixedCameraOrthogonalConfigT
{
	public IVectorInfoT BasePoint { get; set; }

	public float FadeInTime { get; set; }

	public float FadeOutTime { get; set; }

	public byte NullMask { get; set; }

	public IAdjustFixedCameraOrthogonalConfigT()
	{
		BasePoint = null;
		FadeInTime = 0f;
		FadeOutTime = 0f;
		NullMask = 0;
	}
}
