using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorTurnToData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnToData Instance;

	public virtual EActorTurnToMode Type => (EActorTurnToMode)Instance.Type;

	public static IActorTurnToData Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorTurnToData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorTurnToData
		{
			Instance = instance.Value
		};
	}
}
