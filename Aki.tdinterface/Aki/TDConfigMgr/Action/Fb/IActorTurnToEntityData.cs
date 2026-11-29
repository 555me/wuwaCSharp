using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorTurnToEntityData : IActorTurnToData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnToEntityData Instance;

	public override EActorTurnToMode Type => (EActorTurnToMode)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static IActorTurnToEntityData Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnToEntityData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorTurnToEntityData
		{
			Instance = instance.Value
		};
	}
}
