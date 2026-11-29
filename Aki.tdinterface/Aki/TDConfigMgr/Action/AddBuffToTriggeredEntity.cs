using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AddBuffToTriggeredEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AddBuffToTriggeredEntity? FbInstance;

	protected AddBuffToTriggeredEntity_SetValue? PocoInterface;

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

	private AddBuffToTriggeredEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AddBuffToTriggeredEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AddBuffToTriggeredEntity_SetValue());
	}

	public static AddBuffToTriggeredEntity Create(Aki.TDConfigMgr.Action.Fb.AddBuffToTriggeredEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AddBuffToTriggeredEntity
		{
			FbInstance = instance
		};
	}

	public static AddBuffToTriggeredEntity CreateFromSetValue(AddBuffToTriggeredEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AddBuffToTriggeredEntity
		{
			PocoInterface = value
		};
	}

	public AddBuffToTriggeredEntity_SetValue ToSetValue()
	{
		return new AddBuffToTriggeredEntity_SetValue
		{
			BuffIds = BuffIds
		};
	}
}
