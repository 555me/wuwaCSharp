using System.Collections.Generic;

namespace CSharpScript.Game.LevelEntityAbility;

public class LevelAbilityConfig : ILevelAbilityConfig
{
	public EAbilityTickPhase? TickPhase { get; set; }

	public int? TickOrder { get; set; }

	public bool? NeedTickActivate { get; set; }

	public List<EEventName>? Events { get; set; }

	public List<int>? BlockedTags { get; set; }
}
