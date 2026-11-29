using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFurnitureCameraT
{
	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public int Fov { get; set; }

	public IBlendFunctionT FadeInCurve { get; set; }

	public float FadeInTime { get; set; }

	public byte NullMask { get; set; }

	public IFurnitureCameraT()
	{
		Pos = null;
		Rot = null;
		Fov = 0;
		FadeInCurve = null;
		FadeInTime = 0f;
		NullMask = 0;
	}
}
