using Aki.Protocol;

public class AdvanceNoticeData : ActivityBaseData
{
	[StaticVariableRuleIgnore]
	public static bool DebugFlag;

	private bool IsShow;

	private long UnlockTimeStamp;

	protected override void PhraseEx(ActivityData data)
	{
		AdvertisingPageData advertisingPageInfo = data.AdvertisingPageInfo;
		if (advertisingPageInfo == null)
		{
			IsShow = false;
			UnlockTimeStamp = 0L;
		}
		else
		{
			IsShow = advertisingPageInfo.Show;
			UnlockTimeStamp = MathUtils.Instance.LongToNumber(advertisingPageInfo.PointTime);
		}
	}

	public bool GetIsShow()
	{
		return IsShow;
	}

	public void SetIsShow(bool isShow)
	{
		IsShow = isShow;
	}

	public override bool CheckIfInShowTime()
	{
		if (!DebugFlag)
		{
			if (IsShow)
			{
				return base.CheckIfInShowTime();
			}
			return false;
		}
		return base.CheckIfInShowTime();
	}

	public long GetUnlockTimeStamp()
	{
		return UnlockTimeStamp;
	}
}
