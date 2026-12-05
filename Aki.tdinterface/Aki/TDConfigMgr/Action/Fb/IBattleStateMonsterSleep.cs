using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBattleStateMonsterSleep : ISetBattleTagType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBattleStateMonsterSleep Instance;

	public override ESetBattleTagType Type => (ESetBattleTagType)Instance.Type;

	public static IBattleStateMonsterSleep Create(Aki.UniverseEditor.Interface.Fbs.Action.IBattleStateMonsterSleep? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBattleStateMonsterSleep
		{
			Instance = instance.Value
		};
	}
}
