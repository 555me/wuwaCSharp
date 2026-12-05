using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRandomInteractOption
{
	protected Aki.TDConfigMgr.Component.Fb.IRandomInteractOption? FbInstance;

	protected IRandomInteractOption_SetValue? PocoInterface;

	private IInteractOption _OptionCache;

	private bool _OptionInited;

	public virtual int Weight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Weight;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Weight;
		}
		set
		{
			GetOrCreatePoco().Weight = value;
		}
	}

	public virtual IInteractOption Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			if (FbInstance != null)
			{
				_OptionCache = IInteractOption.Create(FbInstance.Option);
			}
			else
			{
				_OptionCache = PocoInterface?.Option;
			}
			return _OptionCache;
		}
		set
		{
			GetOrCreatePoco().Option = value;
			_OptionInited = false;
		}
	}

	private IRandomInteractOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRandomInteractOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRandomInteractOption_SetValue());
	}

	public static IRandomInteractOption Create(Aki.TDConfigMgr.Component.Fb.IRandomInteractOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRandomInteractOption
		{
			FbInstance = instance
		};
	}

	public static IRandomInteractOption CreateFromSetValue(IRandomInteractOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRandomInteractOption
		{
			PocoInterface = value
		};
	}

	public IRandomInteractOption_SetValue ToSetValue()
	{
		return new IRandomInteractOption_SetValue
		{
			Weight = Weight,
			Option = Option
		};
	}
}
