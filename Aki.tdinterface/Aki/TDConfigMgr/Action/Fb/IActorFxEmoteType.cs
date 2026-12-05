using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFxEmoteType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmoteType Instance;

	public virtual EActorFxEmoteType Type => (EActorFxEmoteType)Instance.Type;

	public static IActorFxEmoteType Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmoteType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFxEmoteType
		{
			Instance = instance.Value
		};
	}
}
