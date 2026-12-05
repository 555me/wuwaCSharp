using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorVisibilityEffectDefault : IActorVisibilityEffectType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorVisibilityEffectDefault Instance;

	public override EActorVisibilityEffectType Type => (EActorVisibilityEffectType)Instance.Type;

	public static IActorVisibilityEffectDefault Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorVisibilityEffectDefault? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorVisibilityEffectDefault
		{
			Instance = instance.Value
		};
	}
}
