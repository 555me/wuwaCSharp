using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IKuroSimpleCombatKillMonsterSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IKuroSimpleCombatKillMonsterSystemConfig Instance;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public static IKuroSimpleCombatKillMonsterSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IKuroSimpleCombatKillMonsterSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IKuroSimpleCombatKillMonsterSystemConfig
		{
			Instance = instance.Value
		};
	}
}
