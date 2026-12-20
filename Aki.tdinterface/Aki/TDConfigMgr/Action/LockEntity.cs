using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class LockEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.LockEntity? FbInstance;

	protected LockEntity_SetValue? PocoInterface;

	public virtual List<int> EntityIds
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

	private LockEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new LockEntity_SetValue());
	}

	public static LockEntity Create(Aki.TDConfigMgr.Action.Fb.LockEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LockEntity
		{
			FbInstance = instance
		};
	}

	public static LockEntity CreateFromSetValue(LockEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LockEntity
		{
			PocoInterface = value
		};
	}

	public LockEntity_SetValue ToSetValue()
	{
		return new LockEntity_SetValue
		{
			EntityIds = EntityIds
		};
	}
}
