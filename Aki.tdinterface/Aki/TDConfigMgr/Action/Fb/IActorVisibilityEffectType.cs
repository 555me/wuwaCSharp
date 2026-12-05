using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorVisibilityEffectType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorVisibilityEffectType Instance;

	public virtual EActorVisibilityEffectType Type => (EActorVisibilityEffectType)Instance.Type;

	public static IActorVisibilityEffectType Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorVisibilityEffectType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorVisibilityEffectType
		{
			Instance = instance.Value
		};
	}
}
