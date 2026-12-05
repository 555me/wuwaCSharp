namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITrapDefenseSpawnMonsterGroupT
{
	public int Id { get; set; }

	public int RepeatTimes { get; set; }

	public float RepeatDelayTime { get; set; }

	public float IntervalTime { get; set; }

	public ITrapDefenseSpawnMonsterGroupT()
	{
		Id = 0;
		RepeatTimes = 0;
		RepeatDelayTime = 0f;
		IntervalTime = 0f;
	}
}
