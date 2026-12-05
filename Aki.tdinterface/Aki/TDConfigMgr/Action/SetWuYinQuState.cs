using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetWuYinQuState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetWuYinQuState? FbInstance;

	protected SetWuYinQuState_SetValue? PocoInterface;

	public virtual string WuYinQuName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WuYinQuName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.WuYinQuName;
		}
		set
		{
			GetOrCreatePoco().WuYinQuName = value;
		}
	}

	public virtual EWuYinQuState State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return EWuYinQuState.End;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private SetWuYinQuState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetWuYinQuState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetWuYinQuState_SetValue());
	}

	public static SetWuYinQuState Create(Aki.TDConfigMgr.Action.Fb.SetWuYinQuState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetWuYinQuState
		{
			FbInstance = instance
		};
	}

	public static SetWuYinQuState CreateFromSetValue(SetWuYinQuState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetWuYinQuState
		{
			PocoInterface = value
		};
	}

	public SetWuYinQuState_SetValue ToSetValue()
	{
		return new SetWuYinQuState_SetValue
		{
			WuYinQuName = WuYinQuName,
			State = State
		};
	}
}
