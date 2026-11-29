namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IArcadeGameplayTetrisBoardGameT
{
	public EArcadeGameplayType Type { get; set; }

	public int LevelId { get; set; }

	public IArcadeGameplayTetrisBoardGameT()
	{
		Type = EArcadeGameplayType.DropCatch;
		LevelId = 0;
	}
}
