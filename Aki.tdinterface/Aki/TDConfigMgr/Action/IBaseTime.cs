using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBaseTime
{
	protected Aki.TDConfigMgr.Action.Fb.IBaseTime? FbInstance;

	protected IBaseTime_SetValue? PocoInterface;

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

	public virtual int Minute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Minute;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Minute;
		}
		set
		{
			GetOrCreatePoco().Minute = value;
		}
	}

	private IBaseTime_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBaseTime 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBaseTime_SetValue());
	}

	public static IBaseTime Create(Aki.TDConfigMgr.Action.Fb.IBaseTime? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBaseTime
		{
			FbInstance = instance
		};
	}

	public static IBaseTime CreateFromSetValue(IBaseTime_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBaseTime
		{
			PocoInterface = value
		};
	}

	public IBaseTime_SetValue ToSetValue()
	{
		return new IBaseTime_SetValue
		{
			Hour = Hour,
			Minute = Minute
		};
	}
}
