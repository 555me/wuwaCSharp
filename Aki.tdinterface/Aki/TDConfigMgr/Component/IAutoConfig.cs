using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAutoConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IAutoConfig? FbInstance;

	protected IAutoConfig_SetValue? PocoInterface;

	public virtual bool IsCircle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsCircle;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsCircle;
		}
		set
		{
			GetOrCreatePoco().IsCircle = value;
		}
	}

	public virtual int Interval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Interval;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Interval;
		}
		set
		{
			GetOrCreatePoco().Interval = value;
		}
	}

	private IAutoConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAutoConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAutoConfig_SetValue());
	}

	public static IAutoConfig Create(Aki.TDConfigMgr.Component.Fb.IAutoConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAutoConfig
		{
			FbInstance = instance
		};
	}

	public static IAutoConfig CreateFromSetValue(IAutoConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAutoConfig
		{
			PocoInterface = value
		};
	}

	public IAutoConfig_SetValue ToSetValue()
	{
		return new IAutoConfig_SetValue
		{
			IsCircle = IsCircle,
			Interval = Interval
		};
	}
}
