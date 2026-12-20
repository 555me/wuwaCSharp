using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBlackRockGunMistAbility : IBlackRockGunAbilityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IBlackRockGunMistAbility? FbInstance;

	protected new IBlackRockGunMistAbility_SetValue? PocoInterface;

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

	private IBlackRockGunMistAbility_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IBlackRockGunMistAbility_SetValue());
	}

	public static IBlackRockGunMistAbility Create(Aki.TDConfigMgr.Component.Fb.IBlackRockGunMistAbility? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBlackRockGunMistAbility
		{
			FbInstance = instance
		};
	}

	public static IBlackRockGunMistAbility CreateFromSetValue(IBlackRockGunMistAbility_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBlackRockGunMistAbility
		{
			PocoInterface = value
		};
	}

	public new IBlackRockGunMistAbility_SetValue ToSetValue()
	{
		return new IBlackRockGunMistAbility_SetValue
		{
			Type = Type
		};
	}
}
