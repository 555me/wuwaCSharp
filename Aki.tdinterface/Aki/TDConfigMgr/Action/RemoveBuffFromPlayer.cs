using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RemoveBuffFromPlayer : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RemoveBuffFromPlayer? FbInstance;

	protected RemoveBuffFromPlayer_SetValue? PocoInterface;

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

	private RemoveBuffFromPlayer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new RemoveBuffFromPlayer_SetValue());
	}

	public static RemoveBuffFromPlayer Create(Aki.TDConfigMgr.Action.Fb.RemoveBuffFromPlayer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RemoveBuffFromPlayer
		{
			FbInstance = instance
		};
	}

	public static RemoveBuffFromPlayer CreateFromSetValue(RemoveBuffFromPlayer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RemoveBuffFromPlayer
		{
			PocoInterface = value
		};
	}

	public RemoveBuffFromPlayer_SetValue ToSetValue()
	{
		return new RemoveBuffFromPlayer_SetValue
		{
			BuffIds = BuffIds
		};
	}
}
