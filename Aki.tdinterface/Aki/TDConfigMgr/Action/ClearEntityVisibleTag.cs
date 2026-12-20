using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClearEntityVisibleTag : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClearEntityVisibleTag? FbInstance;

	protected ClearEntityVisibleTag_SetValue? PocoInterface;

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

	private ClearEntityVisibleTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ClearEntityVisibleTag_SetValue());
	}

	public static ClearEntityVisibleTag Create(Aki.TDConfigMgr.Action.Fb.ClearEntityVisibleTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClearEntityVisibleTag
		{
			FbInstance = instance
		};
	}

	public static ClearEntityVisibleTag CreateFromSetValue(ClearEntityVisibleTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClearEntityVisibleTag
		{
			PocoInterface = value
		};
	}

	public ClearEntityVisibleTag_SetValue ToSetValue()
	{
		return new ClearEntityVisibleTag_SetValue
		{
			EntityIds = EntityIds
		};
	}
}
