using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMp4BackgroundColor
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMp4BackgroundColor Instance;

	public virtual EMp4BackgroundColor FadeIn => (EMp4BackgroundColor)Instance.FadeIn;

	public virtual EMp4BackgroundColor FadeOut => (EMp4BackgroundColor)Instance.FadeOut;

	public static IMp4BackgroundColor Create(Aki.UniverseEditor.Interface.Fbs.Action.IMp4BackgroundColor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMp4BackgroundColor
		{
			Instance = instance.Value
		};
	}
}
