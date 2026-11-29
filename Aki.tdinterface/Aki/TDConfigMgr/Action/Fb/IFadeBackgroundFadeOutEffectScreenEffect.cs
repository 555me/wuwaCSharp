using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundFadeOutEffectScreenEffect : IFadeBackgroundFadeOutEffectTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeOutEffectScreenEffect Instance;

	public override EFadeBackgroundFadeOutEffectType Type => (EFadeBackgroundFadeOutEffectType)Instance.Type;

	public virtual string ScreenEffect => Instance.ScreenEffect;

	public static IFadeBackgroundFadeOutEffectScreenEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeOutEffectScreenEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffectScreenEffect
		{
			Instance = instance.Value
		};
	}
}
