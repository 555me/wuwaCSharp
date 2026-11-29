namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISolarSchoolTimeT
{
	public IVisualNovelDateT Date { get; set; }

	public int PeriodId { get; set; }

	public ISolarSchoolTimeT()
	{
		Date = null;
		PeriodId = 0;
	}
}
