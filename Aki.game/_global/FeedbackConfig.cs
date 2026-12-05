using Aki.Config;

public class FeedbackConfig
{
	public static string? GetFeedbackTitle()
	{
		return ConfigCommonParamLang.GetLocalText(ConfigCommonParamById.GetIntConfig("FeedbackTitle").GetValueOrDefault(), (string)null);
	}

	public static string? GetFeedbackPreUrl()
	{
		return ConfigCommonParamById.GetStringConfig("FeedbackUrl");
	}
}
