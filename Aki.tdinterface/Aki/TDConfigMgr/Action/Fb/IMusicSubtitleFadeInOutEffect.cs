using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMusicSubtitleFadeInOutEffect : IMusicSubtitleFadeEffectType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMusicSubtitleFadeInOutEffect Instance;

	public override EMusicSubtitleFadeEffectType Type => (EMusicSubtitleFadeEffectType)Instance.Type;

	public virtual float FadeInTime => Instance.FadeInTime;

	public virtual float FadeOutTime => Instance.FadeOutTime;

	public static IMusicSubtitleFadeInOutEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IMusicSubtitleFadeInOutEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMusicSubtitleFadeInOutEffect
		{
			Instance = instance.Value
		};
	}
}
