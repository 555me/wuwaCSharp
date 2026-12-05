using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISunSpiritPlayerBattleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISunSpiritPlayerBattleConfig Instance;

	public static ISunSpiritPlayerBattleConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ISunSpiritPlayerBattleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISunSpiritPlayerBattleConfig
		{
			Instance = instance.Value
		};
	}
}
