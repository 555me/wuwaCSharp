namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckTrapDefenseEventMonsterKilledT
{
	public ECheckTrapDefenseEvent Type { get; set; }

	public int Id { get; set; }

	public ICheckTrapDefenseEventMonsterKilledT()
	{
		Type = ECheckTrapDefenseEvent.MonsterKilled;
		Id = 0;
	}
}
