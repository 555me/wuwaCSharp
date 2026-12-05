namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IArcadeGameplayDropCatchT
{
	public EArcadeGameplayType Type { get; set; }

	public int LevelId { get; set; }

	public IArcadeGameplayDropCatchT()
	{
		Type = EArcadeGameplayType.DropCatch;
		LevelId = 0;
	}
}
