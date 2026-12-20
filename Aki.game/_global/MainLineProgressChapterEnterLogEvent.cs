public class MainLineProgressChapterEnterLogEvent : PlayerCommonLogData
{
	public int i_country_id;

	public int i_country_progress;

	public int i_chapter_id;

	public int i_chapter_progress;

	public string s_trace_id = "";

	public override string event_id { get; set; } = "1948";
}
