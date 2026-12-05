namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSpringFestivalGuessJokerFirstCompleteT
{
	public ECheckSystemStateType Type { get; set; }

	public int LevelId { get; set; }

	public ICheckSpringFestivalGuessJokerFirstCompleteT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		LevelId = 0;
	}
}
