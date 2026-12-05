using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetBehaviorIsPaused : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetBehaviorIsPaused? FbInstance;

	protected SetBehaviorIsPaused_SetValue? PocoInterface;

	public virtual bool IsPaused
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsPaused;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsPaused;
		}
		set
		{
			GetOrCreatePoco().IsPaused = value;
		}
	}

	private SetBehaviorIsPaused_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetBehaviorIsPaused 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetBehaviorIsPaused_SetValue());
	}

	public static SetBehaviorIsPaused Create(Aki.TDConfigMgr.Action.Fb.SetBehaviorIsPaused? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetBehaviorIsPaused
		{
			FbInstance = instance
		};
	}

	public static SetBehaviorIsPaused CreateFromSetValue(SetBehaviorIsPaused_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetBehaviorIsPaused
		{
			PocoInterface = value
		};
	}

	public SetBehaviorIsPaused_SetValue ToSetValue()
	{
		return new SetBehaviorIsPaused_SetValue
		{
			IsPaused = IsPaused
		};
	}
}
