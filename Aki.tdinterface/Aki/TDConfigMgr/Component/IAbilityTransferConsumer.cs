using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAbilityTransferConsumer : IAbilityTransferRoleBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IAbilityTransferConsumer? FbInstance;

	protected new IAbilityTransferConsumer_SetValue? PocoInterface;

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

	private IAbilityTransferConsumer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IAbilityTransferConsumer_SetValue());
	}

	public static IAbilityTransferConsumer Create(Aki.TDConfigMgr.Component.Fb.IAbilityTransferConsumer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAbilityTransferConsumer
		{
			FbInstance = instance
		};
	}

	public static IAbilityTransferConsumer CreateFromSetValue(IAbilityTransferConsumer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAbilityTransferConsumer
		{
			PocoInterface = value
		};
	}

	public new IAbilityTransferConsumer_SetValue ToSetValue()
	{
		return new IAbilityTransferConsumer_SetValue
		{
			Type = Type,
			Gameplay = Gameplay
		};
	}
}
