using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveOnWallConfigT
{
	public IVectorInfoT WallDetectDir { get; set; }

	public IMoveOnWallConfigT()
	{
		WallDetectDir = null;
	}
}
