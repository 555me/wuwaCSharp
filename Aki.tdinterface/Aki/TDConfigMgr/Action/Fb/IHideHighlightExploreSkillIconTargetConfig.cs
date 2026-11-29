using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideHighlightExploreSkillIconTargetConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideHighlightExploreSkillIconTargetConfig Instance;

	public virtual int SkillType => Instance.SkillType;

	public virtual int? ItemId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ItemId;
		}
	}

	public static IHideHighlightExploreSkillIconTargetConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideHighlightExploreSkillIconTargetConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideHighlightExploreSkillIconTargetConfig
		{
			Instance = instance.Value
		};
	}
}
