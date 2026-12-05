using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SlashAndTowerGotoNextFloor : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SlashAndTowerGotoNextFloor? FbInstance;

	public static SlashAndTowerGotoNextFloor Create(Aki.TDConfigMgr.Action.Fb.SlashAndTowerGotoNextFloor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SlashAndTowerGotoNextFloor
		{
			FbInstance = instance
		};
	}
}
