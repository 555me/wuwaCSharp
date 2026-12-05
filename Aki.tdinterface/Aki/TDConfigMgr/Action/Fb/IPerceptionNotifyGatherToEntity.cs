using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPerceptionNotifyGatherToEntity : IBattleStatePerceptionBehaviorType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPerceptionNotifyGatherToEntity Instance;

	public override EBattleStatePerceptionBehavior Type => (EBattleStatePerceptionBehavior)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static IPerceptionNotifyGatherToEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.IPerceptionNotifyGatherToEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPerceptionNotifyGatherToEntity
		{
			Instance = instance.Value
		};
	}
}
