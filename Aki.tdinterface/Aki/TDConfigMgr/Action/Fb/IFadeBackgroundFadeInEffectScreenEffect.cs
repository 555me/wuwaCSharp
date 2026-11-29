using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundFadeInEffectScreenEffect : IFadeBackgroundFadeInEffectTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeInEffectScreenEffect Instance;

	public override EFadeBackgroundFadeInEffectType Type => (EFadeBackgroundFadeInEffectType)Instance.Type;

	public virtual string ScreenEffect => Instance.ScreenEffect;

	public static IFadeBackgroundFadeInEffectScreenEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeInEffectScreenEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffectScreenEffect
		{
			Instance = instance.Value
		};
	}
}
