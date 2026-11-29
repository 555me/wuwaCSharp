namespace CSharpScript.Game.Module.VisualNovel;

public readonly struct VisualNovelDate
{
	public int Month { get; }

	public int Day { get; }

	public int PeriodId { get; }

	public VisualNovelDate(int month, int day, int periodId)
	{
		Month = month;
		Day = day;
		PeriodId = periodId;
	}
}
