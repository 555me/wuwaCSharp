namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckRhythmSpaceshipReachLevelRankT
{
	public ECheckSystemStateType Type { get; set; }

	public int RhythmSpaceshipLevelId { get; set; }

	public ERhythmSpaceshipLevelRank Rank { get; set; }

	public ICheckRhythmSpaceshipReachLevelRankT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		RhythmSpaceshipLevelId = 0;
		Rank = ERhythmSpaceshipLevelRank.None;
	}
}
