using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkBackgroundImage : ITalkBackground
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackgroundImage Instance;

	public override ETalkBackgroundType Type => (ETalkBackgroundType)Instance.Type;

	public virtual string ImageAsset => Instance.ImageAsset;

	public static ITalkBackgroundImage Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackgroundImage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkBackgroundImage
		{
			Instance = instance.Value
		};
	}
}
