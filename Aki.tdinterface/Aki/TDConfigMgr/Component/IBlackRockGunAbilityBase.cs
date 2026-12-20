using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBlackRockGunAbilityBase
{
	protected Aki.TDConfigMgr.Component.Fb.IBlackRockGunAbilityBase? FbInstance;

	protected IBlackRockGunAbilityBase_SetValue? PocoInterface;

	public virtual EBlackRockGunAbility Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBlackRockGunAbility.Move;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBlackRockGunAbilityBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IBlackRockGunAbilityBase_SetValue());
	}

	public static IBlackRockGunAbilityBase Create(Aki.TDConfigMgr.Component.Fb.IBlackRockGunAbilityBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBlackRockGunAbilityBase
		{
			FbInstance = instance
		};
	}

	public static IBlackRockGunAbilityBase CreateFromSetValue(IBlackRockGunAbilityBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBlackRockGunAbilityBase
		{
			PocoInterface = value
		};
	}

	public IBlackRockGunAbilityBase_SetValue ToSetValue()
	{
		return new IBlackRockGunAbilityBase_SetValue
		{
			Type = Type
		};
	}
}
