using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBattleStateMonsterLanding : ISetBattleTagType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBattleStateMonsterLanding Instance;

	public override ESetBattleTagType Type => (ESetBattleTagType)Instance.Type;

	public static IBattleStateMonsterLanding Create(Aki.UniverseEditor.Interface.Fbs.Action.IBattleStateMonsterLanding? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBattleStateMonsterLanding
		{
			Instance = instance.Value
		};
	}
}
