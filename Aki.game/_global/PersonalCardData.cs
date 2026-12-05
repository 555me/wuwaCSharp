public class PersonalCardData
{
	public int CardId;

	public bool IsRead;

	public bool IsUnLock;

	public PersonalCardData(int cardId, bool isRead, bool isUnLock)
	{
		CardId = cardId;
		IsRead = isRead;
		IsUnLock = isUnLock;
	}

	public void RefreshData(bool isRead, bool isUnLock)
	{
		IsRead = isRead;
		IsUnLock = isUnLock;
	}
}
