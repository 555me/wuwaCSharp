using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ToggleHighlightExploreUi : ActionParams
{
	private IToggleHighlightExploreUi Instance;

	public virtual EHighlightExploreSkillIconType Type => (EHighlightExploreSkillIconType)Instance.Type;

	public virtual EHighlightType? HighlightType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EHighlightType)Instance.HighlightType;
		}
	}

	public static ToggleHighlightExploreUi Create(IToggleHighlightExploreUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ToggleHighlightExploreUi
		{
			Instance = instance.Value
		};
	}
}
