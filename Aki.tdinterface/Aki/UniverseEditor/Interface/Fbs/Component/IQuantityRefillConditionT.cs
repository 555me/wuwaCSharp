namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IQuantityRefillConditionT
{
	public ESpawnMonsterCompleteCondition Type { get; set; }

	public int Quantity { get; set; }

	public float DelayRefill { get; set; }

	public byte NullMask { get; set; }

	public IQuantityRefillConditionT()
	{
		Type = ESpawnMonsterCompleteCondition.AllKill;
		Quantity = 0;
		DelayRefill = 0f;
		NullMask = 0;
	}
}
