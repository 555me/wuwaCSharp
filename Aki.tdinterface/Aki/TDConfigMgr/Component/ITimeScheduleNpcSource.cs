using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimeScheduleNpcSource
{
	protected Aki.TDConfigMgr.Component.Fb.ITimeScheduleNpcSource? FbInstance;

	protected ITimeScheduleNpcSource_SetValue? PocoInterface;

	public virtual ETimeScheduleNpcSourceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETimeScheduleNpcSourceType.EntityTemplate;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITimeScheduleNpcSource_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeScheduleNpcSource 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeScheduleNpcSource_SetValue());
	}

	public static ITimeScheduleNpcSource Create(Aki.TDConfigMgr.Component.Fb.ITimeScheduleNpcSource? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeScheduleNpcSource
		{
			FbInstance = instance
		};
	}

	public static ITimeScheduleNpcSource CreateFromSetValue(ITimeScheduleNpcSource_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeScheduleNpcSource
		{
			PocoInterface = value
		};
	}

	public ITimeScheduleNpcSource_SetValue ToSetValue()
	{
		return new ITimeScheduleNpcSource_SetValue
		{
			Type = Type
		};
	}
}
