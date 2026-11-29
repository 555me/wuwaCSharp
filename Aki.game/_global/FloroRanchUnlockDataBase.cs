public abstract class FloroRanchUnlockDataBase
{
	public int Id;

	public EFloroRanchCardType Type;

	public bool IsUnLock;

	public int ConditionId;

	public bool IsDefaultUnlock => ConditionId == 0;

	public FloroRanchUnlockDataBase(int id, bool isUnLock, int conditionId, EFloroRanchCardType type)
	{
		Id = id;
		IsUnLock = isUnLock;
		ConditionId = conditionId;
		Type = type;
	}

	public void UpdateInfo(bool isUnLock, int conditionId)
	{
		IsUnLock = isUnLock;
		ConditionId = conditionId;
	}
}
