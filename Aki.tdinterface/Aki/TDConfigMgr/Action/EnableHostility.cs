using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableHostility : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableHostility? FbInstance;

	protected EnableHostility_SetValue? PocoInterface;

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

	private EnableHostility_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableHostility 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableHostility_SetValue());
	}

	public static EnableHostility Create(Aki.TDConfigMgr.Action.Fb.EnableHostility? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableHostility
		{
			FbInstance = instance
		};
	}

	public static EnableHostility CreateFromSetValue(EnableHostility_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableHostility
		{
			PocoInterface = value
		};
	}

	public EnableHostility_SetValue ToSetValue()
	{
		return new EnableHostility_SetValue
		{
			IsEnable = IsEnable,
			EntityIds = EntityIds
		};
	}
}
