using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICategoryMatchingConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingConfigBase Instance;

	private ICategoryMatchingCondition? _ConditionCache;

	private bool _ConditionInited;

	private ICategoryMatchingAnimationBase? _AnimationCache;

	private bool _AnimationInited;

	private ICategoryMatchingSucceedBase? _CallbackCache;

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

	public virtual ICategoryMatchingAnimationBase Animation
	{
		get
		{
			if (_AnimationInited)
			{
				return _AnimationCache;
			}
			_AnimationInited = true;
			_AnimationCache = ICategoryMatchingAnimationBase.Create(Instance.Animation);
			return _AnimationCache;
		}
	}

	public virtual ICategoryMatchingSucceedBase Callback
	{
		get
		{
			if (_CallbackInited)
			{
				return _CallbackCache;
			}
			_CallbackInited = true;
			_CallbackCache = ICategoryMatchingSucceedBase.Create(Instance.Callback);
			return _CallbackCache;
		}
	}

	public static ICategoryMatchingConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICategoryMatchingConfigBase
		{
			Instance = instance.Value
		};
	}
}
