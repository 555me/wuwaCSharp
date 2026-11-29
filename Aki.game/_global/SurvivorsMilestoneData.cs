public class SurvivorsMilestoneData
{
	public int Id;

	public int SortId;

	public int Goal;

	public int DropId;

	public bool IsGot;

	public SurvivorsMilestoneData(int id, int sortId, int goal, int dropId, bool isGot = false)
	{
		Id = id;
		SortId = sortId;
		Goal = goal;
		DropId = dropId;
		IsGot = isGot;
	}

	public bool IsReceivable(int currentPoint)
	{
		if (IsAchieved(currentPoint))
		{
			return !IsGot;
		}
		return false;
	}

	public bool IsAchieved(int currentPoint)
	{
		return Goal <= currentPoint;
	}
}
