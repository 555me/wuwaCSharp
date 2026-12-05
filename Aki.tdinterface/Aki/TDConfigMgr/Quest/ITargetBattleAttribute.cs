using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITargetBattleAttribute
{
	protected Aki.TDConfigMgr.Quest.Fb.ITargetBattleAttribute? FbInstance;

	protected ITargetBattleAttribute_SetValue? PocoInterface;

	public virtual ETargetBattleAttribute Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetBattleAttribute.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITargetBattleAttribute_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITargetBattleAttribute 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITargetBattleAttribute_SetValue());
	}

	public static ITargetBattleAttribute Create(Aki.TDConfigMgr.Quest.Fb.ITargetBattleAttribute? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITargetBattleAttribute
		{
			FbInstance = instance
		};
	}

	public static ITargetBattleAttribute CreateFromSetValue(ITargetBattleAttribute_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITargetBattleAttribute
		{
			PocoInterface = value
		};
	}

	public ITargetBattleAttribute_SetValue ToSetValue()
	{
		return new ITargetBattleAttribute_SetValue
		{
			Type = Type
		};
	}
}
