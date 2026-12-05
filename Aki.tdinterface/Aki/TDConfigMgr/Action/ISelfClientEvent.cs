using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISelfClientEvent : IClientEventTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.ISelfClientEvent? FbInstance;

	protected new ISelfClientEvent_SetValue? PocoInterface;

	public override EClientEventTarget Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientEventTarget.Self;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISelfClientEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISelfClientEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISelfClientEvent_SetValue());
	}

	public static ISelfClientEvent Create(Aki.TDConfigMgr.Action.Fb.ISelfClientEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISelfClientEvent
		{
			FbInstance = instance
		};
	}

	public static ISelfClientEvent CreateFromSetValue(ISelfClientEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISelfClientEvent
		{
			PocoInterface = value
		};
	}

	public new ISelfClientEvent_SetValue ToSetValue()
	{
		return new ISelfClientEvent_SetValue
		{
			Type = Type
		};
	}
}
