using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerLookAtT
{
	public IVectorInfoT Pos { get; set; }

	public bool CameraMove { get; set; }

	public bool PlayAnimation { get; set; }

	public byte NullMask { get; set; }

	public IPlayerLookAtT()
	{
		Pos = null;
		CameraMove = false;
		PlayAnimation = false;
		NullMask = 0;
	}
}
