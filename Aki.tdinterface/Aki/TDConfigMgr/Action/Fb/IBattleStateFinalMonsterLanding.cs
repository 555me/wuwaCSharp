using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBattleStateFinalMonsterLanding : ISetBattleTagType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBattleStateFinalMonsterLanding Instance;

	public override ESetBattleTagType Type => (ESetBattleTagType)Instance.Type;

	public static IBattleStateFinalMonsterLanding Create(Aki.UniverseEditor.Interface.Fbs.Action.IBattleStateFinalMonsterLanding? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBattleStateFinalMonsterLanding
		{
			Instance = instance.Value
		};
	}
}
