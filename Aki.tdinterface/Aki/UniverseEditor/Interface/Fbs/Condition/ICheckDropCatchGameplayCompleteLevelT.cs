namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDropCatchGameplayCompleteLevelT
{
	public ECheckSystemStateType Type { get; set; }

	public int LevelId { get; set; }

	public ICheckDropCatchGameplayCompleteLevelT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		LevelId = 0;
	}
}
