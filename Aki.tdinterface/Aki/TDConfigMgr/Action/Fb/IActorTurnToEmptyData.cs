using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorTurnToEmptyData : IActorTurnToData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnToEmptyData Instance;

	public override EActorTurnToMode Type => (EActorTurnToMode)Instance.Type;

	public static IActorTurnToEmptyData Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnToEmptyData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorTurnToEmptyData
		{
			Instance = instance.Value
		};
	}
}
