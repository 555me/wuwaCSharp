using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IICenterTextFadeOut : ICenterTextShowType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IICenterTextFadeOut Instance;

	public override ECenterTextShowAnim Type => (ECenterTextShowAnim)Instance.Type;

	public virtual float FadeInTime => Instance.FadeInTime;

	public virtual float FadeOutTime => Instance.FadeOutTime;

	public static IICenterTextFadeOut Create(Aki.UniverseEditor.Interface.Fbs.Action.IICenterTextFadeOut? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IICenterTextFadeOut
		{
			Instance = instance.Value
		};
	}
}
