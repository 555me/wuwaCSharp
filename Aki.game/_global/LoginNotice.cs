public class LoginNotice
{
	public string Id = string.Empty;

	public string[]? WhiteLists;

	public double ModifyTime;

	public double BeginTime;

	public double EndTime;

	public string Title = string.Empty;

	public string content = string.Empty;

	public void Phrase(LoginNoticeEx ex)
	{
		WhiteLists = ex.whiteList;
		BeginTime = ex.startTimeMs / 1000.0;
		EndTime = ex.endTimeMs / 1000.0;
		Title = ex.title;
		content = ex.content;
	}
}
