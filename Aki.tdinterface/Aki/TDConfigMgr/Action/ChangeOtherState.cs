using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeOtherState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeOtherState? FbInstance;

	protected ChangeOtherState_SetValue? PocoInterface;

	private PlayFlow _StateCache;

	private bool _StateInited;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual PlayFlow State
	{
		get
		{
			if (_StateInited)
			{
				return _StateCache;
			}
			_StateInited = true;
			if (FbInstance != null)
			{
				_StateCache = PlayFlow.Create(FbInstance.State);
			}
			else
			{
				_StateCache = PocoInterface?.State;
			}
			return _StateCache;
		}
		set
		{
			GetOrCreatePoco().State = value;
			_StateInited = false;
		}
	}

	private ChangeOtherState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeOtherState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeOtherState_SetValue());
	}

	public static ChangeOtherState Create(Aki.TDConfigMgr.Action.Fb.ChangeOtherState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeOtherState
		{
			FbInstance = instance
		};
	}

	public static ChangeOtherState CreateFromSetValue(ChangeOtherState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeOtherState
		{
			PocoInterface = value
		};
	}

	public ChangeOtherState_SetValue ToSetValue()
	{
		return new ChangeOtherState_SetValue
		{
			EntityId = EntityId,
			State = State
		};
	}
}
