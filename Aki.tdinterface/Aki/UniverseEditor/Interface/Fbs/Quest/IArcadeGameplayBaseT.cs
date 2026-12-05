namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IArcadeGameplayBaseT
{
	public EArcadeGameplayType Type { get; set; }

	public IArcadeGameplayBaseT()
	{
		Type = EArcadeGameplayType.DropCatch;
	}
}
