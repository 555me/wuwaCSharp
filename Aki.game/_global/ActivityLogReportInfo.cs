public class ActivityLogReportInfo
{
	public int Id { get; set; }

	public int Type { get; set; }

	public ActivityLogReportInfo(int id, int type)
	{
		Id = id;
		Type = type;
	}
}
