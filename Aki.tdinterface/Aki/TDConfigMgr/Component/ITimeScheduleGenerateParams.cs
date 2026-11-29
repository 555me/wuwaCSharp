using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimeScheduleGenerateParams
{
	protected Aki.TDConfigMgr.Component.Fb.ITimeScheduleGenerateParams? FbInstance;

	protected ITimeScheduleGenerateParams_SetValue? PocoInterface;

	public virtual ETimeScheduleGenerateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETimeScheduleGenerateType.FixedIntervalRefresh;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITimeScheduleGenerateParams_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeScheduleGenerateParams 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeScheduleGenerateParams_SetValue());
	}

	public static ITimeScheduleGenerateParams Create(Aki.TDConfigMgr.Component.Fb.ITimeScheduleGenerateParams? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeScheduleGenerateParams
		{
			FbInstance = instance
		};
	}

	public static ITimeScheduleGenerateParams CreateFromSetValue(ITimeScheduleGenerateParams_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeScheduleGenerateParams
		{
			PocoInterface = value
		};
	}

	public ITimeScheduleGenerateParams_SetValue ToSetValue()
	{
		return new ITimeScheduleGenerateParams_SetValue
		{
			Type = Type
		};
	}
}
