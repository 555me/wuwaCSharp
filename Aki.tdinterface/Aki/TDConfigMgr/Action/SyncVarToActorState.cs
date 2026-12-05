using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SyncVarToActorState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SyncVarToActorState? FbInstance;

	protected SyncVarToActorState_SetValue? PocoInterface;

	public virtual string VarName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VarName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.VarName;
		}
		set
		{
			GetOrCreatePoco().VarName = value;
		}
	}

	public virtual string StateKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StateKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.StateKey;
		}
		set
		{
			GetOrCreatePoco().StateKey = value;
		}
	}

	private SyncVarToActorState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SyncVarToActorState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SyncVarToActorState_SetValue());
	}

	public static SyncVarToActorState Create(Aki.TDConfigMgr.Action.Fb.SyncVarToActorState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SyncVarToActorState
		{
			FbInstance = instance
		};
	}

	public static SyncVarToActorState CreateFromSetValue(SyncVarToActorState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SyncVarToActorState
		{
			PocoInterface = value
		};
	}

	public SyncVarToActorState_SetValue ToSetValue()
	{
		return new SyncVarToActorState_SetValue
		{
			VarName = VarName,
			StateKey = StateKey
		};
	}
}
