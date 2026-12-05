using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFxEmoteStopSockets : IActorFxEmoteStopSubType
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorFxEmoteStopSockets? FbInstance;

	protected new IActorFxEmoteStopSockets_SetValue? PocoInterface;

	public override EActorFxEmoteStopSubType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorFxEmoteStopSubType.StopAll;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<string> Sockets
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Sockets;
			}
			return PocoInterface?.Sockets;
		}
		set
		{
			GetOrCreatePoco().Sockets = value;
		}
	}

	private IActorFxEmoteStopSockets_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorFxEmoteStopSockets 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorFxEmoteStopSockets_SetValue());
	}

	public static IActorFxEmoteStopSockets Create(Aki.TDConfigMgr.Action.Fb.IActorFxEmoteStopSockets? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFxEmoteStopSockets
		{
			FbInstance = instance
		};
	}

	public static IActorFxEmoteStopSockets CreateFromSetValue(IActorFxEmoteStopSockets_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFxEmoteStopSockets
		{
			PocoInterface = value
		};
	}

	public new IActorFxEmoteStopSockets_SetValue ToSetValue()
	{
		return new IActorFxEmoteStopSockets_SetValue
		{
			Type = Type,
			Sockets = Sockets
		};
	}
}
