using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class MowingTowerGotoNextFloor : ActionParams
{
	private IMowingTowerGotoNextFloor Instance;

	public static MowingTowerGotoNextFloor Create(IMowingTowerGotoNextFloor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new MowingTowerGotoNextFloor
		{
			Instance = instance.Value
		};
	}
}
