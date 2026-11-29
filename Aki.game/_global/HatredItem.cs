public class HatredItem
{
	public float HatredValue;

	public float TauntValue;

	public double DisengageTime = -1.0;

	public double DecreaseCdEndTime;

	public double DecreaseEndTime;

	public double NextDecreaseTime;

	public double EarliestClearTime;

	public bool InMaxArea;

	public bool InDecreasing => NextDecreaseTime > 0.0;

	public float HatredValueActual => HatredValue + TauntValue;

	public void AfterTriggerHatredDecrease()
	{
		if (Time.Instance.WorldTime > DecreaseEndTime)
		{
			NextDecreaseTime = 0.0;
		}
		else
		{
			NextDecreaseTime += 1000.0;
		}
	}
}
