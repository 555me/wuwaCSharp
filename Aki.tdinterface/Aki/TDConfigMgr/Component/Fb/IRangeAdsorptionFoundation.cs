using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRangeAdsorptionFoundation : IItemFoundationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRangeAdsorptionFoundation Instance;

	private ICategoryMatchingCondition? _ConditionCache;

	private bool _ConditionInited;

	private IAdsorptionMatchingAnimation? _AnimationCache;

	private bool _AnimationInited;

	private ICategoryMatchingAnimation? _CategoryAnimationCache;

	private bool _CategoryAnimationInited;

	private ICategoryMatchingSucceed? _CallbackCache;

	private bool _CallbackInited;

	public override EItemFoundation Type => (EItemFoundation)Instance.Type;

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

	public virtual IAdsorptionMatchingAnimation Animation
	{
		get
		{
			if (_AnimationInited)
			{
				return _AnimationCache;
			}
			_AnimationInited = true;
			_AnimationCache = IAdsorptionMatchingAnimation.Create(Instance.Animation);
			return _AnimationCache;
		}
	}

	public virtual ICategoryMatchingAnimation? CategoryAnimation
	{
		get
		{
			if (_CategoryAnimationInited)
			{
				return _CategoryAnimationCache;
			}
			_CategoryAnimationInited = true;
			_CategoryAnimationCache = ICategoryMatchingAnimation.Create(Instance.CategoryAnimation);
			return _CategoryAnimationCache;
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

	public static IRangeAdsorptionFoundation Create(Aki.UniverseEditor.Interface.Fbs.Component.IRangeAdsorptionFoundation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRangeAdsorptionFoundation
		{
			Instance = instance.Value
		};
	}
}
