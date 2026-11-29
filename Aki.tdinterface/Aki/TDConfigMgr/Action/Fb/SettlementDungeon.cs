using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SettlementDungeon : ActionParams
{
	private ISettlementDungeon Instance;

	public static SettlementDungeon Create(ISettlementDungeon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SettlementDungeon
		{
			Instance = instance.Value
		};
	}
}
