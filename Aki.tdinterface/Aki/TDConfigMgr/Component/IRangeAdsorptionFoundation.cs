using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRangeAdsorptionFoundation : IItemFoundationType
{
	protected new Aki.TDConfigMgr.Component.Fb.IRangeAdsorptionFoundation? FbInstance;

	protected new IRangeAdsorptionFoundation_SetValue? PocoInterface;

	private ICategoryMatchingCondition _ConditionCache;

	private bool _ConditionInited;

	private IAdsorptionMatchingAnimation _AnimationCache;

	private bool _AnimationInited;

	private ICategoryMatchingAnimation _CategoryAnimationCache;

	private bool _CategoryAnimationInited;

	private ICategoryMatchingSucceed _CallbackCache;

	private bool _CallbackInited;

	public override EItemFoundation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EItemFoundation.CategoryMatching;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ICategoryMatchingCondition Condition
	{
		get
		{
			if (_ConditionInited)
			{
				return _ConditionCache;
			}
			_ConditionInited = true;
			if (FbInstance != null)
			{
				_ConditionCache = ICategoryMatchingCondition.Create(FbInstance.Condition);
			}
			else
			{
				_ConditionCache = PocoInterface?.Condition;
			}
			return _ConditionCache;
		}
		set
		{
			GetOrCreatePoco().Condition = value;
			_ConditionInited = false;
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
			if (FbInstance != null)
			{
				_AnimationCache = IAdsorptionMatchingAnimation.Create(FbInstance.Animation);
			}
			else
			{
				_AnimationCache = PocoInterface?.Animation;
			}
			return _AnimationCache;
		}
		set
		{
			GetOrCreatePoco().Animation = value;
			_AnimationInited = false;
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
			if (FbInstance != null)
			{
				_CategoryAnimationCache = ICategoryMatchingAnimation.Create(FbInstance.CategoryAnimation);
			}
			else
			{
				_CategoryAnimationCache = PocoInterface?.CategoryAnimation;
			}
			return _CategoryAnimationCache;
		}
		set
		{
			GetOrCreatePoco().CategoryAnimation = value;
			_CategoryAnimationInited = false;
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
			if (FbInstance != null)
			{
				_CallbackCache = ICategoryMatchingSucceed.Create(FbInstance.Callback);
			}
			else
			{
				_CallbackCache = PocoInterface?.Callback;
			}
			return _CallbackCache;
		}
		set
		{
			GetOrCreatePoco().Callback = value;
			_CallbackInited = false;
		}
	}

	private IRangeAdsorptionFoundation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRangeAdsorptionFoundation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRangeAdsorptionFoundation_SetValue());
	}

	public static IRangeAdsorptionFoundation Create(Aki.TDConfigMgr.Component.Fb.IRangeAdsorptionFoundation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRangeAdsorptionFoundation
		{
			FbInstance = instance
		};
	}

	public static IRangeAdsorptionFoundation CreateFromSetValue(IRangeAdsorptionFoundation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRangeAdsorptionFoundation
		{
			PocoInterface = value
		};
	}

	public new IRangeAdsorptionFoundation_SetValue ToSetValue()
	{
		return new IRangeAdsorptionFoundation_SetValue
		{
			Type = Type,
			Condition = Condition,
			Animation = Animation,
			CategoryAnimation = CategoryAnimation,
			Callback = Callback
		};
	}
}
