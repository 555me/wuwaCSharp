using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AddBuffToFollowShooter : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AddBuffToFollowShooter? FbInstance;

	protected AddBuffToFollowShooter_SetValue? PocoInterface;

	public virtual List<long> BuffIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BuffIds;
			}
			return PocoInterface?.BuffIds;
		}
		set
		{
			GetOrCreatePoco().BuffIds = value;
		}
	}

	public virtual int? FollowShooterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FollowShooterId;
			}
			return PocoInterface?.FollowShooterId;
		}
		set
		{
			GetOrCreatePoco().FollowShooterId = value;
		}
	}

	private AddBuffToFollowShooter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AddBuffToFollowShooter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AddBuffToFollowShooter_SetValue());
	}

	public static AddBuffToFollowShooter Create(Aki.TDConfigMgr.Action.Fb.AddBuffToFollowShooter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AddBuffToFollowShooter
		{
			FbInstance = instance
		};
	}

	public static AddBuffToFollowShooter CreateFromSetValue(AddBuffToFollowShooter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AddBuffToFollowShooter
		{
			PocoInterface = value
		};
	}

	public AddBuffToFollowShooter_SetValue ToSetValue()
	{
		return new AddBuffToFollowShooter_SetValue
		{
			BuffIds = BuffIds,
			FollowShooterId = FollowShooterId
		};
	}
}
