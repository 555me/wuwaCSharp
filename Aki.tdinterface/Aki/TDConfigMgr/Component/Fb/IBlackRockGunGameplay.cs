using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBlackRockGunGameplay : IAbilityTransferGameplayBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBlackRockGunGameplay Instance;

	private Aki.TDConfigMgr.Component.IBlackRockGunAbilityBase _AbilityCache;

	private bool _AbilityInited;

	private List<IBlackRockGunAbilityResponse>? _AbilityResponsesCache;

	private bool _AbilityResponsesInited;

	public override EAbilityTransferGameplay Type => (EAbilityTransferGameplay)Instance.Type;

	public virtual EBlackRockGunAbilitySource? AbilitySource
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EBlackRockGunAbilitySource)Instance.AbilitySource;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IBlackRockGunAbilityBase Ability
	{
		get
		{
			if (_AbilityInited)
			{
				return _AbilityCache;
			}
			_AbilityInited = true;
			_AbilityCache = ComponentReadHelper.ReadIBlackRockGunGameplay_Ability(Instance);
			return _AbilityCache;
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
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int abilityResponsesLength = Instance.AbilityResponsesLength;
			_AbilityResponsesCache = new List<IBlackRockGunAbilityResponse>(abilityResponsesLength);
			for (int i = 0; i < abilityResponsesLength; i++)
			{
				_AbilityResponsesCache.Add(IBlackRockGunAbilityResponse.Create(Instance.AbilityResponses(i)));
			}
			return _AbilityResponsesCache;
		}
	}

	public static IBlackRockGunGameplay Create(Aki.UniverseEditor.Interface.Fbs.Component.IBlackRockGunGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBlackRockGunGameplay
		{
			Instance = instance.Value
		};
	}
}
