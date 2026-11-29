using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICategoryMatchingConfigBase
{
	protected Aki.TDConfigMgr.Component.Fb.ICategoryMatchingConfigBase? FbInstance;

	protected ICategoryMatchingConfigBase_SetValue? PocoInterface;

	private ICategoryMatchingCondition _ConditionCache;

	private bool _ConditionInited;

	private ICategoryMatchingAnimationBase _AnimationCache;

	private bool _AnimationInited;

	private ICategoryMatchingSucceedBase _CallbackCache;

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

	public virtual ICategoryMatchingAnimationBase Animation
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
				_AnimationCache = ICategoryMatchingAnimationBase.Create(FbInstance.Animation);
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

	public virtual ICategoryMatchingSucceedBase Callback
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
				_CallbackCache = ICategoryMatchingSucceedBase.Create(FbInstance.Callback);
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

	private ICategoryMatchingConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICategoryMatchingConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICategoryMatchingConfigBase_SetValue());
	}

	public static ICategoryMatchingConfigBase Create(Aki.TDConfigMgr.Component.Fb.ICategoryMatchingConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICategoryMatchingConfigBase
		{
			FbInstance = instance
		};
	}

	public static ICategoryMatchingConfigBase CreateFromSetValue(ICategoryMatchingConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICategoryMatchingConfigBase
		{
			PocoInterface = value
		};
	}

	public ICategoryMatchingConfigBase_SetValue ToSetValue()
	{
		return new ICategoryMatchingConfigBase_SetValue
		{
			Condition = Condition,
			Animation = Animation,
			Callback = Callback
		};
	}
}
