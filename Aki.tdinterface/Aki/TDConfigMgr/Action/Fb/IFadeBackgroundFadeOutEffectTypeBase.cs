using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundFadeOutEffectTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeOutEffectTypeBase Instance;

	public virtual EFadeBackgroundFadeOutEffectType Type => (EFadeBackgroundFadeOutEffectType)Instance.Type;

	public static IFadeBackgroundFadeOutEffectTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeOutEffectTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffectTypeBase
		{
			Instance = instance.Value
		};
	}
}
