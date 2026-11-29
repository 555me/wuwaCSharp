using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ExecBattleAction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ExecBattleAction? FbInstance;

	protected ExecBattleAction_SetValue? PocoInterface;

	public virtual IExecBattleActionType BattleOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BattleOption;
			}
			return PocoInterface?.BattleOption;
		}
		set
		{
			GetOrCreatePoco().BattleOption = value;
		}
	}

	private ExecBattleAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExecBattleAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExecBattleAction_SetValue());
	}

	public static ExecBattleAction Create(Aki.TDConfigMgr.Action.Fb.ExecBattleAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExecBattleAction
		{
			FbInstance = instance
		};
	}

	public static ExecBattleAction CreateFromSetValue(ExecBattleAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExecBattleAction
		{
			PocoInterface = value
		};
	}

	public ExecBattleAction_SetValue ToSetValue()
	{
		return new ExecBattleAction_SetValue
		{
			BattleOption = BattleOption
		};
	}
}
