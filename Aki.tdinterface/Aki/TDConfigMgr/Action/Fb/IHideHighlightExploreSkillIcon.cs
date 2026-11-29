using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideHighlightExploreSkillIcon : ToggleHighlightExploreUi
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideHighlightExploreSkillIcon Instance;

	private IHideHighlightExploreSkillIconTargetConfig? _TargetConfigCache;

	private bool _TargetConfigInited;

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

	public virtual IHideHighlightExploreSkillIconTargetConfig? TargetConfig
	{
		get
		{
			if (_TargetConfigInited)
			{
				return _TargetConfigCache;
			}
			_TargetConfigInited = true;
			_TargetConfigCache = IHideHighlightExploreSkillIconTargetConfig.Create(Instance.TargetConfig);
			return _TargetConfigCache;
		}
	}

	public static IHideHighlightExploreSkillIcon Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideHighlightExploreSkillIcon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideHighlightExploreSkillIcon
		{
			Instance = instance.Value
		};
	}
}
