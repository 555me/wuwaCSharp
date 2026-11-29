using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrolPositionRefreshOnEntityVisibilityShown : IPatrolPositionRefreshTrigger
{
	protected new Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshOnEntityVisibilityShown? FbInstance;

	protected new IPatrolPositionRefreshOnEntityVisibilityShown_SetValue? PocoInterface;

	public override EPatrolPositionRefreshTriggerType Type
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

	private IPatrolPositionRefreshOnEntityVisibilityShown_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPatrolPositionRefreshOnEntityVisibilityShown 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPatrolPositionRefreshOnEntityVisibilityShown_SetValue());
	}

	public static IPatrolPositionRefreshOnEntityVisibilityShown Create(Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshOnEntityVisibilityShown? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrolPositionRefreshOnEntityVisibilityShown
		{
			FbInstance = instance
		};
	}

	public static IPatrolPositionRefreshOnEntityVisibilityShown CreateFromSetValue(IPatrolPositionRefreshOnEntityVisibilityShown_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrolPositionRefreshOnEntityVisibilityShown
		{
			PocoInterface = value
		};
	}

	public new IPatrolPositionRefreshOnEntityVisibilityShown_SetValue ToSetValue()
	{
		return new IPatrolPositionRefreshOnEntityVisibilityShown_SetValue
		{
			Type = Type
		};
	}
}
