using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeSelfEntityState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeSelfEntityState? FbInstance;

	protected ChangeSelfEntityState_SetValue? PocoInterface;

	public virtual string EntityState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EntityState;
		}
		set
		{
			GetOrCreatePoco().EntityState = value;
		}
	}

	private ChangeSelfEntityState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeSelfEntityState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeSelfEntityState_SetValue());
	}

	public static ChangeSelfEntityState Create(Aki.TDConfigMgr.Action.Fb.ChangeSelfEntityState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeSelfEntityState
		{
			FbInstance = instance
		};
	}

	public static ChangeSelfEntityState CreateFromSetValue(ChangeSelfEntityState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeSelfEntityState
		{
			PocoInterface = value
		};
	}

	public ChangeSelfEntityState_SetValue ToSetValue()
	{
		return new ChangeSelfEntityState_SetValue
		{
			EntityState = EntityState
		};
	}
}
