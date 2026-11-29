using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPerceptionNotifyGatherToPlayer : IBattleStatePerceptionBehaviorType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPerceptionNotifyGatherToPlayer Instance;

	public override EBattleStatePerceptionBehavior Type => (EBattleStatePerceptionBehavior)Instance.Type;

	public static IPerceptionNotifyGatherToPlayer Create(Aki.UniverseEditor.Interface.Fbs.Action.IPerceptionNotifyGatherToPlayer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPerceptionNotifyGatherToPlayer
		{
			Instance = instance.Value
		};
	}
}
