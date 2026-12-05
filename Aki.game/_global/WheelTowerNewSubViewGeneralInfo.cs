using Aki.Config;

internal sealed class WheelTowerNewSubViewGeneralInfo : ActivitySubViewGeneralInfo
{
	protected override (bool, string, long) GetTimeVisibleAndRemainTime()
	{
		return ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityBaseData, ConfigMultiTextLang.GetLocalTextNew("WheelTower_ActivityLimitTimeText", (string)null) ?? string.Empty);
	}
}
