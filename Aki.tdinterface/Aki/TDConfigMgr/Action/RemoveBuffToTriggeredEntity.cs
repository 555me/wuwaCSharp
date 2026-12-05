using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RemoveBuffToTriggeredEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RemoveBuffToTriggeredEntity? FbInstance;

	protected RemoveBuffToTriggeredEntity_SetValue? PocoInterface;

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

	private RemoveBuffToTriggeredEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RemoveBuffToTriggeredEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RemoveBuffToTriggeredEntity_SetValue());
	}

	public static RemoveBuffToTriggeredEntity Create(Aki.TDConfigMgr.Action.Fb.RemoveBuffToTriggeredEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RemoveBuffToTriggeredEntity
		{
			FbInstance = instance
		};
	}

	public static RemoveBuffToTriggeredEntity CreateFromSetValue(RemoveBuffToTriggeredEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RemoveBuffToTriggeredEntity
		{
			PocoInterface = value
		};
	}

	public RemoveBuffToTriggeredEntity_SetValue ToSetValue()
	{
		return new RemoveBuffToTriggeredEntity_SetValue
		{
			BuffIds = BuffIds
		};
	}
}
