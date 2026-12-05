using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntityLookAtT
{
	public int EntityId { get; set; }

	public IVectorInfoT Pos { get; set; }

	public bool CameraMove { get; set; }

	public byte NullMask { get; set; }

	public IEntityLookAtT()
	{
		EntityId = 0;
		Pos = null;
		CameraMove = false;
		NullMask = 0;
	}
}
