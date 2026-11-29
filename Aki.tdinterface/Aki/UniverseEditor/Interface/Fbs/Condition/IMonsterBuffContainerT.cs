namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IMonsterBuffContainerT
{
	public ETargetBuffContainer Type { get; set; }

	public int MonsterEntityId { get; set; }

	public IMonsterBuffContainerT()
	{
		Type = ETargetBuffContainer.Monster;
		MonsterEntityId = 0;
	}
}
