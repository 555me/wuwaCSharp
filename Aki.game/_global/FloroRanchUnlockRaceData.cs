public class FloroRanchUnlockRaceData : FloroRanchUnlockDataBase
{
	private FloroRanchRaceData RaceData;

	public FloroRanchUnlockRaceData(int id, bool isUnLock, int conditionId)
		: base(id, isUnLock, conditionId, EFloroRanchCardType.Race)
	{
	}

	public void SetRaceData(FloroRanchRaceData raceData)
	{
		RaceData = raceData;
	}

	public FloroRanchRaceData GetRaceData()
	{
		return RaceData;
	}

	protected string GetConditionText()
	{
		return LevelGeneralCommons.GetConditionGroupHintText(ConditionId) ?? "";
	}
}
