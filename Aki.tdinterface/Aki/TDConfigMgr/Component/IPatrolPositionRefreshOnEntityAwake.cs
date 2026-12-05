using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrolPositionRefreshOnEntityAwake : IPatrolPositionRefreshTrigger
{
	protected new Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshOnEntityAwake? FbInstance;

	protected new IPatrolPositionRefreshOnEntityAwake_SetValue? PocoInterface;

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

	private IPatrolPositionRefreshOnEntityAwake_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPatrolPositionRefreshOnEntityAwake 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPatrolPositionRefreshOnEntityAwake_SetValue());
	}

	public static IPatrolPositionRefreshOnEntityAwake Create(Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshOnEntityAwake? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrolPositionRefreshOnEntityAwake
		{
			FbInstance = instance
		};
	}

	public static IPatrolPositionRefreshOnEntityAwake CreateFromSetValue(IPatrolPositionRefreshOnEntityAwake_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrolPositionRefreshOnEntityAwake
		{
			PocoInterface = value
		};
	}

	public new IPatrolPositionRefreshOnEntityAwake_SetValue ToSetValue()
	{
		return new IPatrolPositionRefreshOnEntityAwake_SetValue
		{
			Type = Type
		};
	}
}
