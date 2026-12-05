using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AddBuffToEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AddBuffToEntity? FbInstance;

	protected AddBuffToEntity_SetValue? PocoInterface;

	public virtual int? EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			return PocoInterface?.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual List<int>? EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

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

	public virtual List<long>? PersistOnOfflineBuffIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PersistOnOfflineBuffIds;
			}
			return PocoInterface?.PersistOnOfflineBuffIds;
		}
		set
		{
			GetOrCreatePoco().PersistOnOfflineBuffIds = value;
		}
	}

	private AddBuffToEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AddBuffToEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AddBuffToEntity_SetValue());
	}

	public static AddBuffToEntity Create(Aki.TDConfigMgr.Action.Fb.AddBuffToEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AddBuffToEntity
		{
			FbInstance = instance
		};
	}

	public static AddBuffToEntity CreateFromSetValue(AddBuffToEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AddBuffToEntity
		{
			PocoInterface = value
		};
	}

	public AddBuffToEntity_SetValue ToSetValue()
	{
		return new AddBuffToEntity_SetValue
		{
			EntityId = EntityId,
			EntityIds = EntityIds,
			BuffIds = BuffIds,
			PersistOnOfflineBuffIds = PersistOnOfflineBuffIds
		};
	}
}
