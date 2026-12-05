using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IFollowShooterJellyFishAbilityT
{
	public EFollowShooterType Type { get; set; }

	public List<EJellyFishAbilityType> Abilities { get; set; }

	public IFollowShooterJellyFishAbilityT()
	{
		Type = EFollowShooterType.JellyFish;
		Abilities = null;
	}
}
