namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveViewInfo : IRoguelikeAchieveViewInfo
{
	public ERoguelikeAchieveViewMode Mode { get; set; }

	public RogueArchiveInfoData? TempRecordInfo { get; set; }
}
