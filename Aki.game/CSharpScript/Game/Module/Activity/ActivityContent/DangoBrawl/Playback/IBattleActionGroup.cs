using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;

public interface IBattleActionGroup
{
	int GroupUid { get; set; }

	int TriggerMs { get; set; }

	List<IDangoBrawlBattleAction> Actions { get; set; }
}
