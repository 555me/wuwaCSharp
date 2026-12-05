using System;

namespace CSharpScript.Game.LevelEntityAbility;

public class AbilityRegistration
{
	public required Func<ELevelEntityAbilityType, EAbilityTickPhase, int, bool, LevelEntityAbilityBase> Creator { get; init; }

	public required LevelAbilityConfig Config { get; init; }
}
