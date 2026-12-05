using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISunSpiritPlayerBattleConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ISunSpiritPlayerBattleConfig? FbInstance;

	public static ISunSpiritPlayerBattleConfig Create(Aki.TDConfigMgr.Component.Fb.ISunSpiritPlayerBattleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISunSpiritPlayerBattleConfig
		{
			FbInstance = instance
		};
	}
}
