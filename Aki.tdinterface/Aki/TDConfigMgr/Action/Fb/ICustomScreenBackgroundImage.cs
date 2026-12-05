using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICustomScreenBackgroundImage : ICustomScreenTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenBackgroundImage Instance;

	public override ECustomScreenType Type => (ECustomScreenType)Instance.Type;

	public virtual string BackgroundImagePath => Instance.BackgroundImagePath;

	public static ICustomScreenBackgroundImage Create(Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenBackgroundImage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomScreenBackgroundImage
		{
			Instance = instance.Value
		};
	}
}
