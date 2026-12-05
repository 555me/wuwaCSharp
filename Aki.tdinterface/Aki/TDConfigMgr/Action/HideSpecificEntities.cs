using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class HideSpecificEntities : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.HideSpecificEntities? FbInstance;

	protected HideSpecificEntities_SetValue? PocoInterface;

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

	private HideSpecificEntities_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("HideSpecificEntities 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new HideSpecificEntities_SetValue());
	}

	public static HideSpecificEntities Create(Aki.TDConfigMgr.Action.Fb.HideSpecificEntities? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new HideSpecificEntities
		{
			FbInstance = instance
		};
	}

	public static HideSpecificEntities CreateFromSetValue(HideSpecificEntities_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new HideSpecificEntities
		{
			PocoInterface = value
		};
	}

	public HideSpecificEntities_SetValue ToSetValue()
	{
		return new HideSpecificEntities_SetValue
		{
			EntityIds = EntityIds
		};
	}
}
