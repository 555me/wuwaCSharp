using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IBlackRockGunGameplay_SetValue
{
	public EAbilityTransferGameplay Type;

	public EBlackRockGunAbilitySource? AbilitySource;

	public IBlackRockGunAbilityBase? Ability;

	public List<IBlackRockGunAbilityResponse>? AbilityResponses;
}
