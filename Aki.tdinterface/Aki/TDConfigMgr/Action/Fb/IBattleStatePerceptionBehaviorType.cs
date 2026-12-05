using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBattleStatePerceptionBehaviorType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBattleStatePerceptionBehaviorType Instance;

	public virtual EBattleStatePerceptionBehavior Type => (EBattleStatePerceptionBehavior)Instance.Type;

	public static IBattleStatePerceptionBehaviorType Create(Aki.UniverseEditor.Interface.Fbs.Action.IBattleStatePerceptionBehaviorType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBattleStatePerceptionBehaviorType
		{
			Instance = instance.Value
		};
	}
}
