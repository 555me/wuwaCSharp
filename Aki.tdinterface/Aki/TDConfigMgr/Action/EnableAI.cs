using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableAI : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableAI? FbInstance;

	protected EnableAI_SetValue? PocoInterface;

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

	public virtual bool IsEnable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsEnable;
		}
		set
		{
			GetOrCreatePoco().IsEnable = value;
		}
	}

	private EnableAI_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableAI 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableAI_SetValue());
	}

	public static EnableAI Create(Aki.TDConfigMgr.Action.Fb.EnableAI? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableAI
		{
			FbInstance = instance
		};
	}

	public static EnableAI CreateFromSetValue(EnableAI_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableAI
		{
			PocoInterface = value
		};
	}

	public EnableAI_SetValue ToSetValue()
	{
		return new EnableAI_SetValue
		{
			EntityIds = EntityIds,
			IsEnable = IsEnable
		};
	}
}
