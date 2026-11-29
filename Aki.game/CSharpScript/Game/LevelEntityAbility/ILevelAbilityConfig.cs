using System.Collections.Generic;

namespace CSharpScript.Game.LevelEntityAbility;

public interface ILevelAbilityConfig
{
	EAbilityTickPhase? TickPhase { get; set; }

	int? TickOrder { get; set; }

	bool? NeedTickActivate { get; set; }

	List<EEventName>? Events { get; set; }

	List<int>? BlockedTags { get; set; }
}
