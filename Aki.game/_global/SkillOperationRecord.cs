public class SkillOperationRecord
{
	private static readonly string SKILL_RECORD_FMT = "{0},{1},{2}";

	private readonly string Name;

	private int TotalTime;

	private int TotalCount;

	public SkillOperationRecord(string name)
	{
		Name = name;
	}

	public void AddOptCountAndTime(int time, int count = 1)
	{
		TotalTime += time;
		TotalCount += count;
	}

	public override string ToString()
	{
		return StringUtils.Format(SKILL_RECORD_FMT, new string[3]
		{
			Name,
			TotalTime.ToString(),
			TotalCount.ToString()
		});
	}
}
