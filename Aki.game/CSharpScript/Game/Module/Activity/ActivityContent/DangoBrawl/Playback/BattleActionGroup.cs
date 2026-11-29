using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;

public class BattleActionGroup : IBattleActionGroup
{
	public int GroupUid { get; set; }

	public int TriggerMs { get; set; }

	public List<IDangoBrawlBattleAction> Actions { get; set; }
}
