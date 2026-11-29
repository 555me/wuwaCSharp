public class ActivityLinkageTabData
{
	public int TabId;

	public long StartTimeStamp;

	public long EndTimeStamp;

	public bool IsReceive;

	public bool IsInShowTime;

	public bool IsInShowTimeChange()
	{
		bool flag = false;
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		if ((double)StartTimeStamp <= serverTimeStamp && serverTimeStamp <= (double)EndTimeStamp)
		{
			flag = true;
		}
		bool result = flag != IsInShowTime;
		IsInShowTime = flag;
		return result;
	}
}
