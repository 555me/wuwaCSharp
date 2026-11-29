using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrolPositionRefresh
{
	protected Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefresh? FbInstance;

	protected IPatrolPositionRefresh_SetValue? PocoInterface;

	public virtual EPatrolPositionRefreshType Type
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

	private IPatrolPositionRefresh_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPatrolPositionRefresh 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPatrolPositionRefresh_SetValue());
	}

	public static IPatrolPositionRefresh Create(Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefresh? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrolPositionRefresh
		{
			FbInstance = instance
		};
	}

	public static IPatrolPositionRefresh CreateFromSetValue(IPatrolPositionRefresh_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrolPositionRefresh
		{
			PocoInterface = value
		};
	}

	public IPatrolPositionRefresh_SetValue ToSetValue()
	{
		return new IPatrolPositionRefresh_SetValue
		{
			Type = Type
		};
	}
}
