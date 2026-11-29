using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.View.Astrology;

public class ItemInspectDialogueData
{
	public required string TextKey { get; set; }

	public ITalkItem? VoiceTalkItem { get; set; }
}
