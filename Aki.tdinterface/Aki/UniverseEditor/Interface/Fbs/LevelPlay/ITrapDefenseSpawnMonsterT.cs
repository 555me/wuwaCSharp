namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITrapDefenseSpawnMonsterT
{
	public int Id { get; set; }

	public ITrapDefenseSpawnMonsterGroupT MonsterGroup { get; set; }

	public ITrapDefenseSpawnMonsterConditionGroupT Condition { get; set; }

	public string SplineEntityId { get; set; }

	public float DelayTime { get; set; }

	public int EndingCountdown { get; set; }

	public string Desc { get; set; }

	public ITrapDefenseSpawnMonsterT()
	{
		Id = 0;
		MonsterGroup = null;
		Condition = null;
		SplineEntityId = null;
		DelayTime = 0f;
		EndingCountdown = 0;
		Desc = null;
	}
}
