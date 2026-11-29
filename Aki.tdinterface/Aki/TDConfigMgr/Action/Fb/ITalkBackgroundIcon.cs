using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkBackgroundIcon : ITalkBackground
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackgroundIcon Instance;

	public override ETalkBackgroundType Type => (ETalkBackgroundType)Instance.Type;

	public virtual string ImageAsset => Instance.ImageAsset;

	public static ITalkBackgroundIcon Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackgroundIcon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkBackgroundIcon
		{
			Instance = instance.Value
		};
	}
}
