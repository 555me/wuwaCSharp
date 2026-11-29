using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeRandomState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeRandomState? FbInstance;

	protected ChangeRandomState_SetValue? PocoInterface;

	public virtual List<int> StateIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StateIds;
			}
			return PocoInterface?.StateIds;
		}
		set
		{
			GetOrCreatePoco().StateIds = value;
		}
	}

	private ChangeRandomState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeRandomState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeRandomState_SetValue());
	}

	public static ChangeRandomState Create(Aki.TDConfigMgr.Action.Fb.ChangeRandomState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeRandomState
		{
			FbInstance = instance
		};
	}

	public static ChangeRandomState CreateFromSetValue(ChangeRandomState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeRandomState
		{
			PocoInterface = value
		};
	}

	public ChangeRandomState_SetValue ToSetValue()
	{
		return new ChangeRandomState_SetValue
		{
			StateIds = StateIds
		};
	}
}
