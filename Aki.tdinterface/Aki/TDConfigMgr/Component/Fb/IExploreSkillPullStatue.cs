using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillPullStatue : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillPullStatue Instance;

	private ICategoryMatchingCondition? _ConditionCache;

	private bool _ConditionInited;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public virtual ICategoryMatchingCondition Condition
	{
		get
		{
			if (_ConditionInited)
			{
				return _ConditionCache;
			}
			_ConditionInited = true;
			_ConditionCache = ICategoryMatchingCondition.Create(Instance.Condition);
			return _ConditionCache;
		}
	}

	public virtual int StatueInteractPointId => Instance.StatueInteractPointId;

	public static IExploreSkillPullStatue Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillPullStatue? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillPullStatue
		{
			Instance = instance.Value
		};
	}
}
