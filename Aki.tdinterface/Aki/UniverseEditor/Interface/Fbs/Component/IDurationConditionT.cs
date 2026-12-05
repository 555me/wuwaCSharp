namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDurationConditionT
{
	public ESpawnMonsterCompleteCondition Type { get; set; }

	public float Duration { get; set; }

	public bool Refill { get; set; }

	public byte NullMask { get; set; }

	public IDurationConditionT()
	{
		Type = ESpawnMonsterCompleteCondition.AllKill;
		Duration = 0f;
		Refill = false;
		NullMask = 0;
	}
}
