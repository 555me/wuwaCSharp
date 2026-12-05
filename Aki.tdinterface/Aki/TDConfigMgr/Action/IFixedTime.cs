using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFixedTime
{
	protected Aki.TDConfigMgr.Action.Fb.IFixedTime? FbInstance;

	protected IFixedTime_SetValue? PocoInterface;

	public virtual int Hour
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Hour;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Hour;
		}
		set
		{
			GetOrCreatePoco().Hour = value;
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

	private IFixedTime_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFixedTime 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFixedTime_SetValue());
	}

	public static IFixedTime Create(Aki.TDConfigMgr.Action.Fb.IFixedTime? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFixedTime
		{
			FbInstance = instance
		};
	}

	public static IFixedTime CreateFromSetValue(IFixedTime_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFixedTime
		{
			PocoInterface = value
		};
	}

	public IFixedTime_SetValue ToSetValue()
	{
		return new IFixedTime_SetValue
		{
			Hour = Hour,
			Minutes = Minutes
		};
	}
}
