using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrolPositionRefreshAtNearestSplinePointToPlayer : IPatrolPositionRefresh
{
	protected new Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshAtNearestSplinePointToPlayer? FbInstance;

	protected new IPatrolPositionRefreshAtNearestSplinePointToPlayer_SetValue? PocoInterface;

	public override EPatrolPositionRefreshType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPatrolPositionRefreshType.NearestSplinePointToPlayer;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPatrolPositionRefreshAtNearestSplinePointToPlayer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPatrolPositionRefreshAtNearestSplinePointToPlayer 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPatrolPositionRefreshAtNearestSplinePointToPlayer_SetValue());
	}

	public static IPatrolPositionRefreshAtNearestSplinePointToPlayer Create(Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshAtNearestSplinePointToPlayer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrolPositionRefreshAtNearestSplinePointToPlayer
		{
			FbInstance = instance
		};
	}

	public static IPatrolPositionRefreshAtNearestSplinePointToPlayer CreateFromSetValue(IPatrolPositionRefreshAtNearestSplinePointToPlayer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrolPositionRefreshAtNearestSplinePointToPlayer
		{
			PocoInterface = value
		};
	}

	public new IPatrolPositionRefreshAtNearestSplinePointToPlayer_SetValue ToSetValue()
	{
		return new IPatrolPositionRefreshAtNearestSplinePointToPlayer_SetValue
		{
			Type = Type
		};
	}
}
