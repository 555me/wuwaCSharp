using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFxEmoteStopSubType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmoteStopSubType Instance;

	public virtual EActorFxEmoteStopSubType Type => (EActorFxEmoteStopSubType)Instance.Type;

	public static IActorFxEmoteStopSubType Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmoteStopSubType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFxEmoteStopSubType
		{
			Instance = instance.Value
		};
	}
}
