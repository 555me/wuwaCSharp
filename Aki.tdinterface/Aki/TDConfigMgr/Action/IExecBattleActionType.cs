using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExecBattleActionType
{
	protected Aki.TDConfigMgr.Action.Fb.IExecBattleActionType? FbInstance;

	protected IExecBattleActionType_SetValue? PocoInterface;

	public virtual EExecBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecBattleActionType.SetBattleTags;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IExecBattleActionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExecBattleActionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExecBattleActionType_SetValue());
	}

	public static IExecBattleActionType Create(Aki.TDConfigMgr.Action.Fb.IExecBattleActionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExecBattleActionType
		{
			FbInstance = instance
		};
	}

	public static IExecBattleActionType CreateFromSetValue(IExecBattleActionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExecBattleActionType
		{
			PocoInterface = value
		};
	}

	public IExecBattleActionType_SetValue ToSetValue()
	{
		return new IExecBattleActionType_SetValue
		{
			Type = Type
		};
	}
}
