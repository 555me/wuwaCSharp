public class FloroRanchUnlockCardData : FloroRanchUnlockDataBase
{
	private FloroRanchCardData CardData;

	public FloroRanchUnlockCardData(int id, bool isUnLock, int conditionId)
		: base(id, isUnLock, conditionId, EFloroRanchCardType.Phantom)
	{
	}

	public void SetCardData(FloroRanchCardData cardData)
	{
		CardData = cardData;
	}

	public FloroRanchCardData GetCardData()
	{
		return CardData;
	}
}
