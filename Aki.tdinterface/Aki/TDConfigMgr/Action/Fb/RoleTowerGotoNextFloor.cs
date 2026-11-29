using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RoleTowerGotoNextFloor : ActionParams
{
	private IRoleTowerGotoNextFloor Instance;

	public static RoleTowerGotoNextFloor Create(IRoleTowerGotoNextFloor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RoleTowerGotoNextFloor
		{
			Instance = instance.Value
		};
	}
}
