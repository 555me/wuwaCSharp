using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAnEvent : ISceneItemSeqEventCbType
{
	protected new Aki.TDConfigMgr.Component.Fb.IAnEvent? FbInstance;

	protected new IAnEvent_SetValue? PocoInterface;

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

	private IAnEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAnEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAnEvent_SetValue());
	}

	public static IAnEvent Create(Aki.TDConfigMgr.Component.Fb.IAnEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAnEvent
		{
			FbInstance = instance
		};
	}

	public static IAnEvent CreateFromSetValue(IAnEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAnEvent
		{
			PocoInterface = value
		};
	}

	public new IAnEvent_SetValue ToSetValue()
	{
		return new IAnEvent_SetValue
		{
			Type = Type,
			EventName = EventName,
			Action = Action
		};
	}
}
