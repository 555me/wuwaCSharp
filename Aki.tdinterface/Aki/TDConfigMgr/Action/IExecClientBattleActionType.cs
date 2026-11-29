using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExecClientBattleActionType
{
	protected Aki.TDConfigMgr.Action.Fb.IExecClientBattleActionType? FbInstance;

	protected IExecClientBattleActionType_SetValue? PocoInterface;

	public virtual EExecClientBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IExecClientBattleActionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExecClientBattleActionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExecClientBattleActionType_SetValue());
	}

	public static IExecClientBattleActionType Create(Aki.TDConfigMgr.Action.Fb.IExecClientBattleActionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExecClientBattleActionType
		{
			FbInstance = instance
		};
	}

	public static IExecClientBattleActionType CreateFromSetValue(IExecClientBattleActionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExecClientBattleActionType
		{
			PocoInterface = value
		};
	}

	public IExecClientBattleActionType_SetValue ToSetValue()
	{
		return new IExecClientBattleActionType_SetValue
		{
			Type = Type
		};
	}
}
