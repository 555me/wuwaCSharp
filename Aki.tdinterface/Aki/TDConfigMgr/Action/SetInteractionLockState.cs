using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetInteractionLockState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetInteractionLockState? FbInstance;

	protected SetInteractionLockState_SetValue? PocoInterface;

	public virtual bool IsLock
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLock;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsLock;
		}
		set
		{
			GetOrCreatePoco().IsLock = value;
		}
	}

	private SetInteractionLockState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetInteractionLockState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetInteractionLockState_SetValue());
	}

	public static SetInteractionLockState Create(Aki.TDConfigMgr.Action.Fb.SetInteractionLockState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetInteractionLockState
		{
			FbInstance = instance
		};
	}

	public static SetInteractionLockState CreateFromSetValue(SetInteractionLockState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetInteractionLockState
		{
			PocoInterface = value
		};
	}

	public SetInteractionLockState_SetValue ToSetValue()
	{
		return new SetInteractionLockState_SetValue
		{
			IsLock = IsLock
		};
	}
}
