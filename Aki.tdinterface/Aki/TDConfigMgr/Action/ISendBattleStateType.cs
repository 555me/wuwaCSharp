using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISendBattleStateType
{
	protected Aki.TDConfigMgr.Action.Fb.ISendBattleStateType? FbInstance;

	protected ISendBattleStateType_SetValue? PocoInterface;

	public virtual ESetBattleStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetBattleStateType.SetBattleTag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISendBattleStateType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISendBattleStateType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISendBattleStateType_SetValue());
	}

	public static ISendBattleStateType Create(Aki.TDConfigMgr.Action.Fb.ISendBattleStateType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISendBattleStateType
		{
			FbInstance = instance
		};
	}

	public static ISendBattleStateType CreateFromSetValue(ISendBattleStateType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISendBattleStateType
		{
			PocoInterface = value
		};
	}

	public ISendBattleStateType_SetValue ToSetValue()
	{
		return new ISendBattleStateType_SetValue
		{
			Type = Type
		};
	}
}
