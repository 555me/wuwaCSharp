using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class UnlockTeleportTrigger : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.UnlockTeleportTrigger? FbInstance;

	protected UnlockTeleportTrigger_SetValue? PocoInterface;

	public virtual int TeleportId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeleportId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TeleportId;
		}
		set
		{
			GetOrCreatePoco().TeleportId = value;
		}
	}

	private UnlockTeleportTrigger_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("UnlockTeleportTrigger 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new UnlockTeleportTrigger_SetValue());
	}

	public static UnlockTeleportTrigger Create(Aki.TDConfigMgr.Action.Fb.UnlockTeleportTrigger? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new UnlockTeleportTrigger
		{
			FbInstance = instance
		};
	}

	public static UnlockTeleportTrigger CreateFromSetValue(UnlockTeleportTrigger_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new UnlockTeleportTrigger
		{
			PocoInterface = value
		};
	}

	public UnlockTeleportTrigger_SetValue ToSetValue()
	{
		return new UnlockTeleportTrigger_SetValue
		{
			TeleportId = TeleportId
		};
	}
}
