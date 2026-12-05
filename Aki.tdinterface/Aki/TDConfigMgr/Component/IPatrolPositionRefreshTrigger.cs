using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrolPositionRefreshTrigger
{
	protected Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshTrigger? FbInstance;

	protected IPatrolPositionRefreshTrigger_SetValue? PocoInterface;

	public virtual EPatrolPositionRefreshTriggerType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPatrolPositionRefreshTriggerType.EntityAwake;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPatrolPositionRefreshTrigger_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPatrolPositionRefreshTrigger 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPatrolPositionRefreshTrigger_SetValue());
	}

	public static IPatrolPositionRefreshTrigger Create(Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshTrigger? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrolPositionRefreshTrigger
		{
			FbInstance = instance
		};
	}

	public static IPatrolPositionRefreshTrigger CreateFromSetValue(IPatrolPositionRefreshTrigger_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrolPositionRefreshTrigger
		{
			PocoInterface = value
		};
	}

	public IPatrolPositionRefreshTrigger_SetValue ToSetValue()
	{
		return new IPatrolPositionRefreshTrigger_SetValue
		{
			Type = Type
		};
	}
}
