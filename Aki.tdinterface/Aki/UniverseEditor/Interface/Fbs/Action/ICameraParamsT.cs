using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraParamsT
{
	public float Aperture { get; set; }

	public float FocalLength { get; set; }

	public float FocusDistance { get; set; }

	public float FocalRegion { get; set; }

	public float Fov { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public byte NullMask { get; set; }

	public ICameraParamsT()
	{
		Aperture = 0f;
		FocalLength = 0f;
		FocusDistance = 0f;
		FocalRegion = 0f;
		Fov = 0f;
		Pos = null;
		Rot = null;
		NullMask = 0;
	}
}
