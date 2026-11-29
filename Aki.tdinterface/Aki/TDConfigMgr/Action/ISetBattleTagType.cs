using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetBattleTagType
{
	protected Aki.TDConfigMgr.Action.Fb.ISetBattleTagType? FbInstance;

	protected ISetBattleTagType_SetValue? PocoInterface;

	public virtual ESetBattleTagType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetBattleTagType.BattleMonsterLanding;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISetBattleTagType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetBattleTagType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetBattleTagType_SetValue());
	}

	public static ISetBattleTagType Create(Aki.TDConfigMgr.Action.Fb.ISetBattleTagType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetBattleTagType
		{
			FbInstance = instance
		};
	}

	public static ISetBattleTagType CreateFromSetValue(ISetBattleTagType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetBattleTagType
		{
			PocoInterface = value
		};
	}

	public ISetBattleTagType_SetValue ToSetValue()
	{
		return new ISetBattleTagType_SetValue
		{
			Type = Type
		};
	}
}
