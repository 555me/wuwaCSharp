using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimeScheduleRefreshPosition
{
	protected Aki.TDConfigMgr.Component.Fb.ITimeScheduleRefreshPosition? FbInstance;

	protected ITimeScheduleRefreshPosition_SetValue? PocoInterface;

	public virtual ETimeScheduleRefreshPositionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETimeScheduleRefreshPositionType.FixedPositions;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITimeScheduleRefreshPosition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeScheduleRefreshPosition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeScheduleRefreshPosition_SetValue());
	}

	public static ITimeScheduleRefreshPosition Create(Aki.TDConfigMgr.Component.Fb.ITimeScheduleRefreshPosition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeScheduleRefreshPosition
		{
			FbInstance = instance
		};
	}

	public static ITimeScheduleRefreshPosition CreateFromSetValue(ITimeScheduleRefreshPosition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeScheduleRefreshPosition
		{
			PocoInterface = value
		};
	}

	public ITimeScheduleRefreshPosition_SetValue ToSetValue()
	{
		return new ITimeScheduleRefreshPosition_SetValue
		{
			Type = Type
		};
	}
}
