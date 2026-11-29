using Aki.Config;

public class NoticeConfig
{
	public static string? GetNoticeTitle()
	{
		return ConfigCommonParamLang.GetLocalText(ConfigCommonParamById.GetIntConfig("NoticeTitle").GetValueOrDefault(), (string)null);
	}

	public static string? GetNoticeUrl()
	{
		return ConfigCommonParamById.GetStringConfig("NoticeUrl");
	}
}
