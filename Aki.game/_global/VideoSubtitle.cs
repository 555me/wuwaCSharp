public class VideoSubtitle
{
	public int ShowMoment;

	public int Duration;

	public string CaptionText;

	public int CaptionId;

	public bool IsPlaySubtitleVoice;

	public VideoSubtitle(int showMoment, int duration, string captionText, int captionId, bool isPlaySubtitleVoice)
	{
		ShowMoment = showMoment;
		Duration = duration;
		CaptionText = captionText;
		CaptionId = captionId;
		IsPlaySubtitleVoice = isPlaySubtitleVoice;
	}
}
