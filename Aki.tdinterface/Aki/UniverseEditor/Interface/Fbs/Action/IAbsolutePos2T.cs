using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAbsolutePos2T
{
	public EPos2 Type { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IAbsolutePos2T()
	{
		Type = EPos2.Player;
		Pos = null;
	}
}
