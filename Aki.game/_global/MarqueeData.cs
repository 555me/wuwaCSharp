using System.Collections.Generic;
using CSharpScript.Core.Common;

public class MarqueeData
{
	public string Id = "";

	public List<string>? WhiteLists;

	public double ModifyTime;

	public string? Content = "";

	public List<MarqueeContent>? Contents;

	public double BeginTime;

	public double EndTime;

	public int ScrollInterval;

	public int ScrollTimes;

	public int ShowInFight;

	public int ShowInPhotograph;

	public List<int>? Platform;

	public List<string>? Channel;

	public bool IsClientMarquee;

	public string LocalTextKey = "";

	public bool UseLocalTextKey;

	private const int MARQUEEPLATFORMPC = 1;

	private const int MARQUEEPLATFORMIOS = 2;

	private const int MARQUEEPLATFORMANDROID = 3;

	public void RefreshContent()
	{
		if (Contents == null)
		{
			return;
		}
		MarqueeContent marqueeContent = null;
		foreach (MarqueeContent content in Contents)
		{
			if (content.language == LanguageSystem.Instance.PackageLanguage)
			{
				marqueeContent = content;
				break;
			}
		}
		if (marqueeContent != null)
		{
			Content = marqueeContent.content;
		}
		if (string.IsNullOrEmpty(Content))
		{
			if (Contents != null && Contents.Count > 0)
			{
				Content = Contents[0].content;
			}
			else
			{
				Content = "";
			}
		}
	}

	public void Phrase(MarqueeDataEx data)
	{
		Id = data.id.ToString();
		EndTime = data.endTimeMs / 1000.0;
		BeginTime = data.startTimeMs / 1000.0;
		WhiteLists = data.whiteList;
		ScrollInterval = data.timeInterval;
		ScrollTimes = data.times;
		Contents = data.contents;
		RefreshContent();
		Platform = data.platform;
		Channel = data.channel;
	}

	public bool CheckPlatformAndChannelIfShow()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		string item = "";
		if (KuroSdkController.Instance.CanUseSdk())
		{
			item = KuroSdkController.Instance.GetChannelId();
		}
		if (Channel != null && Channel.Count > 0 && !Channel.Contains(item))
		{
			return false;
		}
		int item2 = 1;
		if ((int)Info.Instance.PlatformType == 2)
		{
			item2 = 2;
		}
		else if ((int)Info.Instance.PlatformType == 1)
		{
			item2 = 3;
		}
		if (Platform != null && Platform.Count > 0 && !Platform.Contains(item2))
		{
			return false;
		}
		return true;
	}
}
