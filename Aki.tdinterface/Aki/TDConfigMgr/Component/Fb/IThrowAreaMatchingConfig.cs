using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IThrowAreaMatchingConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IThrowAreaMatchingConfig Instance;

	private ICategoryMatchingCondition? _ConditionCache;

	private bool _ConditionInited;

	private ICategoryMatchingSucceed? _CallbackCache;

	private bool _CallbackInited;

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

	public virtual ICategoryMatchingSucceed? Callback
	{
		get
		{
			if (_CallbackInited)
			{
				return _CallbackCache;
			}
			_CallbackInited = true;
			_CallbackCache = ICategoryMatchingSucceed.Create(Instance.Callback);
			return _CallbackCache;
		}
	}

	public static IThrowAreaMatchingConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IThrowAreaMatchingConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IThrowAreaMatchingConfig
		{
			Instance = instance.Value
		};
	}
}
