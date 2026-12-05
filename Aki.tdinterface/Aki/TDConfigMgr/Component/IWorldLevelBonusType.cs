using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWorldLevelBonusType
{
	protected Aki.TDConfigMgr.Component.Fb.IWorldLevelBonusType? FbInstance;

	protected IWorldLevelBonusType_SetValue? PocoInterface;

	public virtual EWorldLevelBonus Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWorldLevelBonus.WorldLevelTable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWorldLevelBonusType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWorldLevelBonusType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWorldLevelBonusType_SetValue());
	}

	public static IWorldLevelBonusType Create(Aki.TDConfigMgr.Component.Fb.IWorldLevelBonusType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWorldLevelBonusType
		{
			FbInstance = instance
		};
	}

	public static IWorldLevelBonusType CreateFromSetValue(IWorldLevelBonusType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWorldLevelBonusType
		{
			PocoInterface = value
		};
	}

	public IWorldLevelBonusType_SetValue ToSetValue()
	{
		return new IWorldLevelBonusType_SetValue
		{
			Type = Type
		};
	}
}
