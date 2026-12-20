using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAbilityTransferGameplayBase
{
	protected Aki.TDConfigMgr.Component.Fb.IAbilityTransferGameplayBase? FbInstance;

	protected IAbilityTransferGameplayBase_SetValue? PocoInterface;

	public virtual EAbilityTransferGameplay Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAbilityTransferGameplay.BlackRockGun;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAbilityTransferGameplayBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IAbilityTransferGameplayBase_SetValue());
	}

	public static IAbilityTransferGameplayBase Create(Aki.TDConfigMgr.Component.Fb.IAbilityTransferGameplayBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAbilityTransferGameplayBase
		{
			FbInstance = instance
		};
	}

	public static IAbilityTransferGameplayBase CreateFromSetValue(IAbilityTransferGameplayBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAbilityTransferGameplayBase
		{
			PocoInterface = value
		};
	}

	public IAbilityTransferGameplayBase_SetValue ToSetValue()
	{
		return new IAbilityTransferGameplayBase_SetValue
		{
			Type = Type
		};
	}
}
