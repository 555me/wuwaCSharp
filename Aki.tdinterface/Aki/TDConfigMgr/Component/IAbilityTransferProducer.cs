using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAbilityTransferProducer : IAbilityTransferRoleBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IAbilityTransferProducer? FbInstance;

	protected new IAbilityTransferProducer_SetValue? PocoInterface;

	private IBlackRockGunGameplay _GameplayCache;

	private bool _GameplayInited;

	public override EAbilityTransferRole Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAbilityTransferRole.Producer;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IBlackRockGunGameplay Gameplay
	{
		get
		{
			if (_GameplayInited)
			{
				return _GameplayCache;
			}
			_GameplayInited = true;
			if (FbInstance != null)
			{
				_GameplayCache = IBlackRockGunGameplay.Create(FbInstance.Gameplay);
			}
			else
			{
				_GameplayCache = PocoInterface?.Gameplay;
			}
			return _GameplayCache;
		}
		set
		{
			GetOrCreatePoco().Gameplay = value;
			_GameplayInited = false;
		}
	}

	private IAbilityTransferProducer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IAbilityTransferProducer_SetValue());
	}

	public static IAbilityTransferProducer Create(Aki.TDConfigMgr.Component.Fb.IAbilityTransferProducer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAbilityTransferProducer
		{
			FbInstance = instance
		};
	}

	public static IAbilityTransferProducer CreateFromSetValue(IAbilityTransferProducer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAbilityTransferProducer
		{
			PocoInterface = value
		};
	}

	public new IAbilityTransferProducer_SetValue ToSetValue()
	{
		return new IAbilityTransferProducer_SetValue
		{
			Type = Type,
			Gameplay = Gameplay
		};
	}
}
