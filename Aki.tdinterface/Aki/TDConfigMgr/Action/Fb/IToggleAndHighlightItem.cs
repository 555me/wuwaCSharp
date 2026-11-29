using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IToggleAndHighlightItem : ToggleHighlightExploreUi
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IToggleAndHighlightItem Instance;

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

	public virtual int ItemId => Instance.ItemId;

	public virtual int SkillType => Instance.SkillType;

	public virtual bool? IsShowTips
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsShowTips;
		}
	}

	public virtual bool? IsSwitchBack
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsSwitchBack;
		}
	}

	public static IToggleAndHighlightItem Create(Aki.UniverseEditor.Interface.Fbs.Action.IToggleAndHighlightItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IToggleAndHighlightItem
		{
			Instance = instance.Value
		};
	}
}
