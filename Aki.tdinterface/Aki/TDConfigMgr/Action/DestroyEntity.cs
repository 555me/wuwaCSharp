using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DestroyEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DestroyEntity? FbInstance;

	protected DestroyEntity_SetValue? PocoInterface;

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

	public virtual bool? DelayDestroy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayDestroy;
			}
			return PocoInterface?.DelayDestroy;
		}
		set
		{
			GetOrCreatePoco().DelayDestroy = value;
		}
	}

	private DestroyEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DestroyEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DestroyEntity_SetValue());
	}

	public static DestroyEntity Create(Aki.TDConfigMgr.Action.Fb.DestroyEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DestroyEntity
		{
			FbInstance = instance
		};
	}

	public static DestroyEntity CreateFromSetValue(DestroyEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DestroyEntity
		{
			PocoInterface = value
		};
	}

	public DestroyEntity_SetValue ToSetValue()
	{
		return new DestroyEntity_SetValue
		{
			EntityIds = EntityIds,
			DelayDestroy = DelayDestroy
		};
	}
}
