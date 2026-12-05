namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckTrapDefenseBdBuffQualityUpT
{
	public ECheckTrapDefenseEvent Type { get; set; }

	public ICheckTrapDefenseBdBuffQualityUpT()
	{
		Type = ECheckTrapDefenseEvent.MonsterKilled;
	}
}
