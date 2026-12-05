using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IShowHighlightExploreSkillIcon : ToggleHighlightExploreUi
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IShowHighlightExploreSkillIcon Instance;

	public override EHighlightExploreSkillIconType Type => (EHighlightExploreSkillIconType)Instance.Type;

	public override EHighlightType? HighlightType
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

	public virtual int SkillType => Instance.SkillType;

	public virtual float Duration => Instance.Duration;

	public virtual bool? IsSwitchBack
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsSwitchBack;
		}
	}

	public static IShowHighlightExploreSkillIcon Create(Aki.UniverseEditor.Interface.Fbs.Action.IShowHighlightExploreSkillIcon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowHighlightExploreSkillIcon
		{
			Instance = instance.Value
		};
	}
}
