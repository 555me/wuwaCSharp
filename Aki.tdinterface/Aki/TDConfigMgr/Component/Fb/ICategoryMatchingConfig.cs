using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICategoryMatchingConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingConfig Instance;

	private ICategoryMatchingCondition? _ConditionCache;

	private bool _ConditionInited;

	private ICategoryMatchingAnimation? _AnimationCache;

	private bool _AnimationInited;

	private ICategoryMatchingSucceed? _CallbackCache;

	private bool _CallbackInited;

	private IItemLockingConfig? _ItemLockingConfigCache;

	private bool _ItemLockingConfigInited;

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

	public virtual ICategoryMatchingAnimation Animation
	{
		get
		{
			if (_AnimationInited)
			{
				return _AnimationCache;
			}
			_AnimationInited = true;
			_AnimationCache = ICategoryMatchingAnimation.Create(Instance.Animation);
			return _AnimationCache;
		}
	}

	public virtual ICategoryMatchingSucceed Callback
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

	public virtual IItemLockingConfig? ItemLockingConfig
	{
		get
		{
			if (_ItemLockingConfigInited)
			{
				return _ItemLockingConfigCache;
			}
			_ItemLockingConfigInited = true;
			_ItemLockingConfigCache = IItemLockingConfig.Create(Instance.ItemLockingConfig);
			return _ItemLockingConfigCache;
		}
	}

	public static ICategoryMatchingConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICategoryMatchingConfig
		{
			Instance = instance.Value
		};
	}
}
