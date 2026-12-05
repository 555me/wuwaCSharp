using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SendAiEvent : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SendAiEvent? FbInstance;

	protected SendAiEvent_SetValue? PocoInterface;

	public virtual int? EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			return PocoInterface?.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual EAiEventType EventType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventType;
			}
			if (PocoInterface == null)
			{
				return EAiEventType.CatAndDogPlayFlow;
			}
			return PocoInterface.EventType;
		}
		set
		{
			GetOrCreatePoco().EventType = value;
		}
	}

	private SendAiEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SendAiEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SendAiEvent_SetValue());
	}

	public static SendAiEvent Create(Aki.TDConfigMgr.Action.Fb.SendAiEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SendAiEvent
		{
			FbInstance = instance
		};
	}

	public static SendAiEvent CreateFromSetValue(SendAiEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SendAiEvent
		{
			PocoInterface = value
		};
	}

	public SendAiEvent_SetValue ToSetValue()
	{
		return new SendAiEvent_SetValue
		{
			EntityId = EntityId,
			EventType = EventType
		};
	}
}
