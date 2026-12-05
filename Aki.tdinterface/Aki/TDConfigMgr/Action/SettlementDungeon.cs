using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SettlementDungeon : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SettlementDungeon? FbInstance;

	public static SettlementDungeon Create(Aki.TDConfigMgr.Action.Fb.SettlementDungeon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SettlementDungeon
		{
			FbInstance = instance
		};
	}
}
