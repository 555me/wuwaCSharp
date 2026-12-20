using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IThrowAreaMatchingConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IThrowAreaMatchingConfig? FbInstance;

	protected IThrowAreaMatchingConfig_SetValue? PocoInterface;

	private ICategoryMatchingCondition _ConditionCache;

	private bool _ConditionInited;

	private ICategoryMatchingSucceed _CallbackCache;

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

	private IThrowAreaMatchingConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IThrowAreaMatchingConfig_SetValue());
	}

	public static IThrowAreaMatchingConfig Create(Aki.TDConfigMgr.Component.Fb.IThrowAreaMatchingConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IThrowAreaMatchingConfig
		{
			FbInstance = instance
		};
	}

	public static IThrowAreaMatchingConfig CreateFromSetValue(IThrowAreaMatchingConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IThrowAreaMatchingConfig
		{
			PocoInterface = value
		};
	}

	public IThrowAreaMatchingConfig_SetValue ToSetValue()
	{
		return new IThrowAreaMatchingConfig_SetValue
		{
			Condition = Condition,
			Callback = Callback
		};
	}
}
