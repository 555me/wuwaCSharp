using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkBackgroundSpineImage : ITalkBackground
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackgroundSpineImage Instance;

	public override ETalkBackgroundType Type => (ETalkBackgroundType)Instance.Type;

	public virtual int Id => Instance.Id;

	public virtual bool? IsLoop
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsLoop;
		}
	}

	public static ITalkBackgroundSpineImage Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackgroundSpineImage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkBackgroundSpineImage
		{
			Instance = instance.Value
		};
	}
}
