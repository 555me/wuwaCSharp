public class FloroRanchUnlockToyData : FloroRanchUnlockDataBase
{
	private FloroRanchToyData ToyData;

	public FloroRanchUnlockToyData(int id, bool isUnLock, int conditionId)
		: base(id, isUnLock, conditionId, EFloroRanchCardType.Toy)
	{
	}

	public void SetToyData(FloroRanchToyData toyData)
	{
		ToyData = toyData;
	}

	public FloroRanchToyData GetToyData()
	{
		return ToyData;
	}
}
