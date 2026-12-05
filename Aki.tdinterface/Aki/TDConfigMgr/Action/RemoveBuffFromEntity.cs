using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RemoveBuffFromEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RemoveBuffFromEntity? FbInstance;

	protected RemoveBuffFromEntity_SetValue? PocoInterface;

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

	private RemoveBuffFromEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RemoveBuffFromEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RemoveBuffFromEntity_SetValue());
	}

	public static RemoveBuffFromEntity Create(Aki.TDConfigMgr.Action.Fb.RemoveBuffFromEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RemoveBuffFromEntity
		{
			FbInstance = instance
		};
	}

	public static RemoveBuffFromEntity CreateFromSetValue(RemoveBuffFromEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RemoveBuffFromEntity
		{
			PocoInterface = value
		};
	}

	public RemoveBuffFromEntity_SetValue ToSetValue()
	{
		return new RemoveBuffFromEntity_SetValue
		{
			EntityId = EntityId,
			EntityIds = EntityIds,
			BuffIds = BuffIds
		};
	}
}
