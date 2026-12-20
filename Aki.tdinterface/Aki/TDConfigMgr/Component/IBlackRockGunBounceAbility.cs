using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBlackRockGunBounceAbility : IBlackRockGunAbilityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IBlackRockGunBounceAbility? FbInstance;

	protected new IBlackRockGunBounceAbility_SetValue? PocoInterface;

	public override EBlackRockGunAbility Type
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

	private IBlackRockGunBounceAbility_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IBlackRockGunBounceAbility_SetValue());
	}

	public static IBlackRockGunBounceAbility Create(Aki.TDConfigMgr.Component.Fb.IBlackRockGunBounceAbility? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBlackRockGunBounceAbility
		{
			FbInstance = instance
		};
	}

	public static IBlackRockGunBounceAbility CreateFromSetValue(IBlackRockGunBounceAbility_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBlackRockGunBounceAbility
		{
			PocoInterface = value
		};
	}

	public new IBlackRockGunBounceAbility_SetValue ToSetValue()
	{
		return new IBlackRockGunBounceAbility_SetValue
		{
			Type = Type
		};
	}
}
