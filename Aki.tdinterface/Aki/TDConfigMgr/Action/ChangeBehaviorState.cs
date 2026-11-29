using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeBehaviorState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeBehaviorState? FbInstance;

	protected ChangeBehaviorState_SetValue? PocoInterface;

	public virtual int StateId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StateId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StateId;
		}
		set
		{
			GetOrCreatePoco().StateId = value;
		}
	}

	public virtual bool IsInstant
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsInstant;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsInstant;
		}
		set
		{
			GetOrCreatePoco().IsInstant = value;
		}
	}

	private ChangeBehaviorState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeBehaviorState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeBehaviorState_SetValue());
	}

	public static ChangeBehaviorState Create(Aki.TDConfigMgr.Action.Fb.ChangeBehaviorState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeBehaviorState
		{
			FbInstance = instance
		};
	}

	public static ChangeBehaviorState CreateFromSetValue(ChangeBehaviorState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeBehaviorState
		{
			PocoInterface = value
		};
	}

	public ChangeBehaviorState_SetValue ToSetValue()
	{
		return new ChangeBehaviorState_SetValue
		{
			StateId = StateId,
			IsInstant = IsInstant
		};
	}
}
