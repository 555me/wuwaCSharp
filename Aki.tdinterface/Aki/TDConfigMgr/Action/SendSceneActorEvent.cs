using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SendSceneActorEvent : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SendSceneActorEvent? FbInstance;

	protected SendSceneActorEvent_SetValue? PocoInterface;

	public virtual ISceneActorEvent ActorEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActorEvent;
			}
			return PocoInterface?.ActorEvent;
		}
		set
		{
			GetOrCreatePoco().ActorEvent = value;
		}
	}

	private SendSceneActorEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SendSceneActorEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SendSceneActorEvent_SetValue());
	}

	public static SendSceneActorEvent Create(Aki.TDConfigMgr.Action.Fb.SendSceneActorEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SendSceneActorEvent
		{
			FbInstance = instance
		};
	}

	public static SendSceneActorEvent CreateFromSetValue(SendSceneActorEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SendSceneActorEvent
		{
			PocoInterface = value
		};
	}

	public SendSceneActorEvent_SetValue ToSetValue()
	{
		return new SendSceneActorEvent_SetValue
		{
			ActorEvent = ActorEvent
		};
	}
}
