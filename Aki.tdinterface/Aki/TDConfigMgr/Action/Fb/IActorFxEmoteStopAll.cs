using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFxEmoteStopAll : IActorFxEmoteStopSubType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmoteStopAll Instance;

	public override EActorFxEmoteStopSubType Type => (EActorFxEmoteStopSubType)Instance.Type;

	public static IActorFxEmoteStopAll Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmoteStopAll? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFxEmoteStopAll
		{
			Instance = instance.Value
		};
	}
}
