using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class ICameraParamT
{
	public int CameraId { get; set; }

	public string Name { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public int Fov { get; set; }

	public int Aperture { get; set; }

	public int FocalLength { get; set; }

	public int FocusDistance { get; set; }

	public byte NullMask { get; set; }

	public ICameraParamT()
	{
		CameraId = 0;
		Name = null;
		Pos = null;
		Rot = null;
		Fov = 0;
		Aperture = 0;
		FocalLength = 0;
		FocusDistance = 0;
		NullMask = 0;
	}
}
