using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneItemSeqEventCbType
{
	protected Aki.TDConfigMgr.Component.Fb.ISceneItemSeqEventCbType? FbInstance;

	protected ISceneItemSeqEventCbType_SetValue? PocoInterface;

	private ActionInfo _ActionCache;

	private bool _ActionInited;

	public virtual ESceneItemSeqEventCbType Type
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

	public virtual ActionInfo Action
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

	private ISceneItemSeqEventCbType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneItemSeqEventCbType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneItemSeqEventCbType_SetValue());
	}

	public static ISceneItemSeqEventCbType Create(Aki.TDConfigMgr.Component.Fb.ISceneItemSeqEventCbType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneItemSeqEventCbType
		{
			FbInstance = instance
		};
	}

	public static ISceneItemSeqEventCbType CreateFromSetValue(ISceneItemSeqEventCbType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneItemSeqEventCbType
		{
			PocoInterface = value
		};
	}

	public ISceneItemSeqEventCbType_SetValue ToSetValue()
	{
		return new ISceneItemSeqEventCbType_SetValue
		{
			Type = Type,
			EventName = EventName,
			Action = Action
		};
	}
}
