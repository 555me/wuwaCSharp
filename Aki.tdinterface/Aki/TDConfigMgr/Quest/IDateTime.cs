using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDateTime
{
	protected Aki.TDConfigMgr.Quest.Fb.IDateTime? FbInstance;

	protected IDateTime_SetValue? PocoInterface;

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

	public virtual int? Days
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Days;
			}
			return PocoInterface?.Days;
		}
		set
		{
			GetOrCreatePoco().Days = value;
		}
	}

	private IDateTime_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDateTime 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDateTime_SetValue());
	}

	public static IDateTime Create(Aki.TDConfigMgr.Quest.Fb.IDateTime? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDateTime
		{
			FbInstance = instance
		};
	}

	public static IDateTime CreateFromSetValue(IDateTime_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDateTime
		{
			PocoInterface = value
		};
	}

	public IDateTime_SetValue ToSetValue()
	{
		return new IDateTime_SetValue
		{
			Hours = Hours,
			Minutes = Minutes,
			Days = Days
		};
	}
}
