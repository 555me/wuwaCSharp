using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAreaBouns : IWorldLevelBonusType
{
	protected new Aki.TDConfigMgr.Component.Fb.IAreaBouns? FbInstance;

	protected new IAreaBouns_SetValue? PocoInterface;

	public override EWorldLevelBonus Type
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

	private IAreaBouns_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAreaBouns 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAreaBouns_SetValue());
	}

	public static IAreaBouns Create(Aki.TDConfigMgr.Component.Fb.IAreaBouns? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAreaBouns
		{
			FbInstance = instance
		};
	}

	public static IAreaBouns CreateFromSetValue(IAreaBouns_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAreaBouns
		{
			PocoInterface = value
		};
	}

	public new IAreaBouns_SetValue ToSetValue()
	{
		return new IAreaBouns_SetValue
		{
			Type = Type
		};
	}
}
