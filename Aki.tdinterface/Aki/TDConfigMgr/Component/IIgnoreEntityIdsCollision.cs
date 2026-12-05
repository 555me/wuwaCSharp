using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IIgnoreEntityIdsCollision
{
	protected Aki.TDConfigMgr.Component.Fb.IIgnoreEntityIdsCollision? FbInstance;

	protected IIgnoreEntityIdsCollision_SetValue? PocoInterface;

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

	private IIgnoreEntityIdsCollision_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IIgnoreEntityIdsCollision 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IIgnoreEntityIdsCollision_SetValue());
	}

	public static IIgnoreEntityIdsCollision Create(Aki.TDConfigMgr.Component.Fb.IIgnoreEntityIdsCollision? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IIgnoreEntityIdsCollision
		{
			FbInstance = instance
		};
	}

	public static IIgnoreEntityIdsCollision CreateFromSetValue(IIgnoreEntityIdsCollision_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IIgnoreEntityIdsCollision
		{
			PocoInterface = value
		};
	}

	public IIgnoreEntityIdsCollision_SetValue ToSetValue()
	{
		return new IIgnoreEntityIdsCollision_SetValue
		{
			EntityIds = EntityIds
		};
	}
}
