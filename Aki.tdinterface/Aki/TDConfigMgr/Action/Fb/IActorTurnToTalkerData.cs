using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorTurnToTalkerData : IActorTurnToData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnToTalkerData Instance;

	public override EActorTurnToMode Type => (EActorTurnToMode)Instance.Type;

	public static IActorTurnToTalkerData Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnToTalkerData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorTurnToTalkerData
		{
			Instance = instance.Value
		};
	}
}
