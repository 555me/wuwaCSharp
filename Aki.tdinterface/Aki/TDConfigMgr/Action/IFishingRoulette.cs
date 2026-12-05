using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFishingRoulette : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IFishingRoulette? FbInstance;

	protected new IFishingRoulette_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFishingRoulette_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFishingRoulette 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFishingRoulette_SetValue());
	}

	public static IFishingRoulette Create(Aki.TDConfigMgr.Action.Fb.IFishingRoulette? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFishingRoulette
		{
			FbInstance = instance
		};
	}

	public static IFishingRoulette CreateFromSetValue(IFishingRoulette_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFishingRoulette
		{
			PocoInterface = value
		};
	}

	public new IFishingRoulette_SetValue ToSetValue()
	{
		return new IFishingRoulette_SetValue
		{
			Type = Type
		};
	}
}
