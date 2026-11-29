namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckTrapDefenseEventBaseT
{
	public ECheckTrapDefenseEvent Type { get; set; }

	public ICheckTrapDefenseEventBaseT()
	{
		Type = ECheckTrapDefenseEvent.MonsterKilled;
	}
}
