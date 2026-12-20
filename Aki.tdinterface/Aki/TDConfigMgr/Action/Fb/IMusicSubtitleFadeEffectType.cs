using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMusicSubtitleFadeEffectType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMusicSubtitleFadeEffectType Instance;

	public virtual EMusicSubtitleFadeEffectType Type => (EMusicSubtitleFadeEffectType)Instance.Type;

	public static IMusicSubtitleFadeEffectType Create(Aki.UniverseEditor.Interface.Fbs.Action.IMusicSubtitleFadeEffectType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMusicSubtitleFadeEffectType
		{
			Instance = instance.Value
		};
	}
}
