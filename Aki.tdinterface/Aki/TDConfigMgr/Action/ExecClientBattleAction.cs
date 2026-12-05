using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ExecClientBattleAction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ExecClientBattleAction? FbInstance;

	protected ExecClientBattleAction_SetValue? PocoInterface;

	public virtual IExecClientBattleActionType ClientBattleOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ClientBattleOption;
			}
			return PocoInterface?.ClientBattleOption;
		}
		set
		{
			GetOrCreatePoco().ClientBattleOption = value;
		}
	}

	private ExecClientBattleAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExecClientBattleAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExecClientBattleAction_SetValue());
	}

	public static ExecClientBattleAction Create(Aki.TDConfigMgr.Action.Fb.ExecClientBattleAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExecClientBattleAction
		{
			FbInstance = instance
		};
	}

	public static ExecClientBattleAction CreateFromSetValue(ExecClientBattleAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExecClientBattleAction
		{
			PocoInterface = value
		};
	}

	public ExecClientBattleAction_SetValue ToSetValue()
	{
		return new ExecClientBattleAction_SetValue
		{
			ClientBattleOption = ClientBattleOption
		};
	}
}
