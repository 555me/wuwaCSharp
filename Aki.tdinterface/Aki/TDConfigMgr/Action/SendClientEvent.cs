using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SendClientEvent : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SendClientEvent? FbInstance;

	protected SendClientEvent_SetValue? PocoInterface;

	public virtual string EventName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EventName;
		}
		set
		{
			GetOrCreatePoco().EventName = value;
		}
	}

	public virtual IClientEventTarget Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	private SendClientEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SendClientEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SendClientEvent_SetValue());
	}

	public static SendClientEvent Create(Aki.TDConfigMgr.Action.Fb.SendClientEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SendClientEvent
		{
			FbInstance = instance
		};
	}

	public static SendClientEvent CreateFromSetValue(SendClientEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SendClientEvent
		{
			PocoInterface = value
		};
	}

	public SendClientEvent_SetValue ToSetValue()
	{
		return new SendClientEvent_SetValue
		{
			EventName = EventName,
			Target = Target
		};
	}
}
