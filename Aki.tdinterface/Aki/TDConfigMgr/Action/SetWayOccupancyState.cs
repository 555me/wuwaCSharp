using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetWayOccupancyState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetWayOccupancyState? FbInstance;

	protected SetWayOccupancyState_SetValue? PocoInterface;

	public virtual bool Occupy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Occupy;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Occupy;
		}
		set
		{
			GetOrCreatePoco().Occupy = value;
		}
	}

	public virtual List<int> TargetWay
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetWay;
			}
			return PocoInterface?.TargetWay;
		}
		set
		{
			GetOrCreatePoco().TargetWay = value;
		}
	}

	private SetWayOccupancyState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetWayOccupancyState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetWayOccupancyState_SetValue());
	}

	public static SetWayOccupancyState Create(Aki.TDConfigMgr.Action.Fb.SetWayOccupancyState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetWayOccupancyState
		{
			FbInstance = instance
		};
	}

	public static SetWayOccupancyState CreateFromSetValue(SetWayOccupancyState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetWayOccupancyState
		{
			PocoInterface = value
		};
	}

	public SetWayOccupancyState_SetValue ToSetValue()
	{
		return new SetWayOccupancyState_SetValue
		{
			Occupy = Occupy,
			TargetWay = TargetWay
		};
	}
}
