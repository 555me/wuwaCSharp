using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBlackRockGunGameplay : IAbilityTransferGameplayBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IBlackRockGunGameplay? FbInstance;

	protected new IBlackRockGunGameplay_SetValue? PocoInterface;

	private List<IBlackRockGunAbilityResponse>? _AbilityResponsesCache;

	private bool _AbilityResponsesInited;

	public override EAbilityTransferGameplay Type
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

	public virtual EBlackRockGunAbilitySource? AbilitySource
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AbilitySource;
			}
			return PocoInterface?.AbilitySource;
		}
		set
		{
			GetOrCreatePoco().AbilitySource = value;
		}
	}

	public virtual IBlackRockGunAbilityBase? Ability
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Ability;
			}
			return PocoInterface?.Ability;
		}
		set
		{
			GetOrCreatePoco().Ability = value;
		}
	}

	public virtual List<IBlackRockGunAbilityResponse>? AbilityResponses
	{
		get
		{
			if (_AbilityResponsesInited)
			{
				return _AbilityResponsesCache;
			}
			_AbilityResponsesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IBlackRockGunAbilityResponse> abilityResponses = FbInstance.AbilityResponses;
				if (abilityResponses != null)
				{
					_AbilityResponsesCache = new List<IBlackRockGunAbilityResponse>(abilityResponses.Count);
					for (int i = 0; i < abilityResponses.Count; i++)
					{
						_AbilityResponsesCache.Add(IBlackRockGunAbilityResponse.Create(abilityResponses[i]));
					}
				}
			}
			else
			{
				_AbilityResponsesCache = PocoInterface?.AbilityResponses;
			}
			return _AbilityResponsesCache;
		}
		set
		{
			GetOrCreatePoco().AbilityResponses = value;
			_AbilityResponsesInited = false;
		}
	}

	private IBlackRockGunGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IBlackRockGunGameplay_SetValue());
	}

	public static IBlackRockGunGameplay Create(Aki.TDConfigMgr.Component.Fb.IBlackRockGunGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBlackRockGunGameplay
		{
			FbInstance = instance
		};
	}

	public static IBlackRockGunGameplay CreateFromSetValue(IBlackRockGunGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBlackRockGunGameplay
		{
			PocoInterface = value
		};
	}

	public new IBlackRockGunGameplay_SetValue ToSetValue()
	{
		return new IBlackRockGunGameplay_SetValue
		{
			Type = Type,
			AbilitySource = AbilitySource,
			Ability = Ability,
			AbilityResponses = AbilityResponses
		};
	}
}
