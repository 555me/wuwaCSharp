using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFixedDateTime
{
	protected Aki.TDConfigMgr.Component.Fb.IFixedDateTime? FbInstance;

	protected IFixedDateTime_SetValue? PocoInterface;

	public virtual int Hours
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Hours;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Hours;
		}
		set
		{
			GetOrCreatePoco().Hours = value;
		}
	}

	public virtual int Minutes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Minutes;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Minutes;
		}
		set
		{
			GetOrCreatePoco().Minutes = value;
		}
	}

	public virtual int Seconds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Seconds;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Seconds;
		}
		set
		{
			GetOrCreatePoco().Seconds = value;
		}
	}

	private IFixedDateTime_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFixedDateTime 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFixedDateTime_SetValue());
	}

	public static IFixedDateTime Create(Aki.TDConfigMgr.Component.Fb.IFixedDateTime? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFixedDateTime
		{
			FbInstance = instance
		};
	}

	public static IFixedDateTime CreateFromSetValue(IFixedDateTime_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFixedDateTime
		{
			PocoInterface = value
		};
	}

	public IFixedDateTime_SetValue ToSetValue()
	{
		return new IFixedDateTime_SetValue
		{
			Hours = Hours,
			Minutes = Minutes,
			Seconds = Seconds
		};
	}
}
