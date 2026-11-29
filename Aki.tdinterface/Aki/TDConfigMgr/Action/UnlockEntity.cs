using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class UnlockEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.UnlockEntity? FbInstance;

	protected UnlockEntity_SetValue? PocoInterface;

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

	private UnlockEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("UnlockEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new UnlockEntity_SetValue());
	}

	public static UnlockEntity Create(Aki.TDConfigMgr.Action.Fb.UnlockEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new UnlockEntity
		{
			FbInstance = instance
		};
	}

	public static UnlockEntity CreateFromSetValue(UnlockEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new UnlockEntity
		{
			PocoInterface = value
		};
	}

	public UnlockEntity_SetValue ToSetValue()
	{
		return new UnlockEntity_SetValue
		{
			EntityIds = EntityIds
		};
	}
}
