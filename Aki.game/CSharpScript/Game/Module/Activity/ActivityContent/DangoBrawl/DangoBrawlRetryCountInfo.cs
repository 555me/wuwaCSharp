namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlRetryCountInfo
{
	public bool HasRetry;

	public bool NeedAnim;

	public DangoBrawlRetryCountInfo(bool hasRetry, bool needAnim = false)
	{
		HasRetry = hasRetry;
		NeedAnim = needAnim;
	}
}
