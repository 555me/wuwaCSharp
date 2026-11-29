public class SdkLoadPopUpViewData
{
	public int ForceCloseTime = 5;

	public string OpenReason = "";

	public static SdkLoadPopUpViewData Create(int forceCloseTime, string openReason)
	{
		return new SdkLoadPopUpViewData
		{
			ForceCloseTime = forceCloseTime,
			OpenReason = openReason
		};
	}
}
