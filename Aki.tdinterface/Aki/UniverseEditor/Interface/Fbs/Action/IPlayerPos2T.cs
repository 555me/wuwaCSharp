using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerPos2T
{
	public EPos2 Type { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IPlayerPos2T()
	{
		Type = EPos2.Player;
		Offset = null;
	}
}
