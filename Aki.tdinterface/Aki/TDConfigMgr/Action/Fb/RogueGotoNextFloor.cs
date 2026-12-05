using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RogueGotoNextFloor : ActionParams
{
	private IRogueGotoNextFloor Instance;

	public static RogueGotoNextFloor Create(IRogueGotoNextFloor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RogueGotoNextFloor
		{
			Instance = instance.Value
		};
	}
}
