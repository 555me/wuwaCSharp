using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IAddTimeStateCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IAddTimeStateCondition Instance;

	private IEntityStateCondition? _ConditionCache;

	private bool _ConditionInited;

	public virtual IEntityStateCondition Condition
	{
		get
		{
			if (_ConditionInited)
			{
				return _ConditionCache;
			}
			_ConditionInited = true;
			_ConditionCache = IEntityStateCondition.Create(Instance.Condition);
			return _ConditionCache;
		}
	}

	public virtual int AddTime => Instance.AddTime;

	public static IAddTimeStateCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.IAddTimeStateCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAddTimeStateCondition
		{
			Instance = instance.Value
		};
	}
}
