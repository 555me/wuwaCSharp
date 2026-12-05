using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetBattleState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetBattleState? FbInstance;

	protected SetBattleState_SetValue? PocoInterface;

	public virtual ISendBattleStateType StateOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StateOption;
			}
			return PocoInterface?.StateOption;
		}
		set
		{
			GetOrCreatePoco().StateOption = value;
		}
	}

	private SetBattleState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetBattleState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetBattleState_SetValue());
	}

	public static SetBattleState Create(Aki.TDConfigMgr.Action.Fb.SetBattleState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetBattleState
		{
			FbInstance = instance
		};
	}

	public static SetBattleState CreateFromSetValue(SetBattleState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetBattleState
		{
			PocoInterface = value
		};
	}

	public SetBattleState_SetValue ToSetValue()
	{
		return new SetBattleState_SetValue
		{
			StateOption = StateOption
		};
	}
}
