using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundFadeInEffectTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeInEffectTypeBase Instance;

	public virtual EFadeBackgroundFadeInEffectType Type => (EFadeBackgroundFadeInEffectType)Instance.Type;

	public static IFadeBackgroundFadeInEffectTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeInEffectTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffectTypeBase
		{
			Instance = instance.Value
		};
	}
}
