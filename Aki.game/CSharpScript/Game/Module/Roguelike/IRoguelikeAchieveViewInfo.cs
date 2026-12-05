namespace CSharpScript.Game.Module.Roguelike;

public interface IRoguelikeAchieveViewInfo
{
	ERoguelikeAchieveViewMode Mode { get; set; }

	RogueArchiveInfoData? TempRecordInfo { get; set; }
}
