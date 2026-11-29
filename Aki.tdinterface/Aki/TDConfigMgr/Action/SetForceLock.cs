using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetForceLock : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetForceLock? FbInstance;

	protected SetForceLock_SetValue? PocoInterface;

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

	public virtual bool IsLocked
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLocked;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsLocked;
		}
		set
		{
			GetOrCreatePoco().IsLocked = value;
		}
	}

	private SetForceLock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetForceLock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetForceLock_SetValue());
	}

	public static SetForceLock Create(Aki.TDConfigMgr.Action.Fb.SetForceLock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetForceLock
		{
			FbInstance = instance
		};
	}

	public static SetForceLock CreateFromSetValue(SetForceLock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetForceLock
		{
			PocoInterface = value
		};
	}

	public SetForceLock_SetValue ToSetValue()
	{
		return new SetForceLock_SetValue
		{
			EntityId = EntityId,
			IsLocked = IsLocked
		};
	}
}
