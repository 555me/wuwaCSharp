using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorTurnToPlayerData : IActorTurnToData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnToPlayerData Instance;

	public override EActorTurnToMode Type => (EActorTurnToMode)Instance.Type;

	public static IActorTurnToPlayerData Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnToPlayerData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorTurnToPlayerData
		{
			Instance = instance.Value
		};
	}
}
