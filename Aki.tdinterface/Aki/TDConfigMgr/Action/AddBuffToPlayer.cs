using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AddBuffToPlayer : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AddBuffToPlayer? FbInstance;

	protected AddBuffToPlayer_SetValue? PocoInterface;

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

	public virtual List<long>? PersistOnDestroyBuffIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PersistOnDestroyBuffIds;
			}
			return PocoInterface?.PersistOnDestroyBuffIds;
		}
		set
		{
			GetOrCreatePoco().PersistOnDestroyBuffIds = value;
		}
	}

	private AddBuffToPlayer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AddBuffToPlayer 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AddBuffToPlayer_SetValue());
	}

	public static AddBuffToPlayer Create(Aki.TDConfigMgr.Action.Fb.AddBuffToPlayer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AddBuffToPlayer
		{
			FbInstance = instance
		};
	}

	public static AddBuffToPlayer CreateFromSetValue(AddBuffToPlayer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AddBuffToPlayer
		{
			PocoInterface = value
		};
	}

	public AddBuffToPlayer_SetValue ToSetValue()
	{
		return new AddBuffToPlayer_SetValue
		{
			BuffIds = BuffIds,
			PersistOnDestroyBuffIds = PersistOnDestroyBuffIds
		};
	}
}
