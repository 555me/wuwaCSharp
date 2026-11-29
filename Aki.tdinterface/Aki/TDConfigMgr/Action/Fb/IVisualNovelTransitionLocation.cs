using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelTransitionLocation : IVisualNovelTransitionConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelTransitionLocation Instance;

	public override EVisualNovelTransitionType Type => (EVisualNovelTransitionType)Instance.Type;

	public virtual int LocationId => Instance.LocationId;

	public virtual int? TransitionBackgroundId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TransitionBackgroundId;
		}
	}

	public static IVisualNovelTransitionLocation Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelTransitionLocation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelTransitionLocation
		{
			Instance = instance.Value
		};
	}
}
