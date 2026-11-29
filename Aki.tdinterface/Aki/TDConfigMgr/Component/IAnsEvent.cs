using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAnsEvent : ISceneItemSeqEventCbType
{
	protected new Aki.TDConfigMgr.Component.Fb.IAnsEvent? FbInstance;

	protected new IAnsEvent_SetValue? PocoInterface;

	private ActionInfo _ActionCache;

	private bool _ActionInited;

	public override ESceneItemSeqEventCbType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneItemSeqEventCbType.ANS;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override string EventName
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

	public override ActionInfo Action
	{
		get
		{
			if (_ActionInited)
			{
				return _ActionCache;
			}
			_ActionInited = true;
			if (FbInstance != null)
			{
				_ActionCache = ActionInfo.Create(FbInstance.Action);
			}
			else
			{
				_ActionCache = PocoInterface?.Action;
			}
			return _ActionCache;
		}
		set
		{
			GetOrCreatePoco().Action = value;
			_ActionInited = false;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private IAnsEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAnsEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAnsEvent_SetValue());
	}

	public static IAnsEvent Create(Aki.TDConfigMgr.Component.Fb.IAnsEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAnsEvent
		{
			FbInstance = instance
		};
	}

	public static IAnsEvent CreateFromSetValue(IAnsEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAnsEvent
		{
			PocoInterface = value
		};
	}

	public new IAnsEvent_SetValue ToSetValue()
	{
		return new IAnsEvent_SetValue
		{
			Type = Type,
			EventName = EventName,
			Action = Action,
			Duration = Duration
		};
	}
}
