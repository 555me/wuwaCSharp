using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeState? FbInstance;

	protected ChangeState_SetValue? PocoInterface;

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

	private ChangeState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeState_SetValue());
	}

	public static ChangeState Create(Aki.TDConfigMgr.Action.Fb.ChangeState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeState
		{
			FbInstance = instance
		};
	}

	public static ChangeState CreateFromSetValue(ChangeState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeState
		{
			PocoInterface = value
		};
	}

	public ChangeState_SetValue ToSetValue()
	{
		return new ChangeState_SetValue
		{
			StateId = StateId
		};
	}
}
