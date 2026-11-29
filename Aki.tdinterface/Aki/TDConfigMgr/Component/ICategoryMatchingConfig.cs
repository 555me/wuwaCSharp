using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICategoryMatchingConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ICategoryMatchingConfig? FbInstance;

	protected ICategoryMatchingConfig_SetValue? PocoInterface;

	private ICategoryMatchingCondition _ConditionCache;

	private bool _ConditionInited;

	private ICategoryMatchingAnimation _AnimationCache;

	private bool _AnimationInited;

	private ICategoryMatchingSucceed _CallbackCache;

	private bool _CallbackInited;

	private IItemLockingConfig _ItemLockingConfigCache;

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

	public virtual ICategoryMatchingAnimation Animation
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
				_AnimationCache = ICategoryMatchingAnimation.Create(FbInstance.Animation);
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

	public virtual ICategoryMatchingSucceed Callback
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

	public virtual IItemLockingConfig? ItemLockingConfig
	{
		get
		{
			if (_ItemLockingConfigInited)
			{
				return _ItemLockingConfigCache;
			}
			_ItemLockingConfigInited = true;
			if (FbInstance != null)
			{
				_ItemLockingConfigCache = IItemLockingConfig.Create(FbInstance.ItemLockingConfig);
			}
			else
			{
				_ItemLockingConfigCache = PocoInterface?.ItemLockingConfig;
			}
			return _ItemLockingConfigCache;
		}
		set
		{
			GetOrCreatePoco().ItemLockingConfig = value;
			_ItemLockingConfigInited = false;
		}
	}

	private ICategoryMatchingConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICategoryMatchingConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICategoryMatchingConfig_SetValue());
	}

	public static ICategoryMatchingConfig Create(Aki.TDConfigMgr.Component.Fb.ICategoryMatchingConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICategoryMatchingConfig
		{
			FbInstance = instance
		};
	}

	public static ICategoryMatchingConfig CreateFromSetValue(ICategoryMatchingConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICategoryMatchingConfig
		{
			PocoInterface = value
		};
	}

	public ICategoryMatchingConfig_SetValue ToSetValue()
	{
		return new ICategoryMatchingConfig_SetValue
		{
			Condition = Condition,
			Animation = Animation,
			Callback = Callback,
			ItemLockingConfig = ItemLockingConfig
		};
	}
}
