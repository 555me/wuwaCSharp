using Aki.Config;

public class PhoneMsgInputTimeData
{
	public int DelayTime;

	public int MinChatNum;

	public int MaxChatNum;

	public PhoneMsgInputTimeData(PhoneInputTime config)
	{
		DelayTime = config.DelayTime;
		MinChatNum = config.StartChatNum;
		MaxChatNum = config.EndChatNum;
	}

	public int GetDelayTime(int chatNum)
	{
		if (MinChatNum <= chatNum && (MaxChatNum == 0 || chatNum < MaxChatNum))
		{
			return DelayTime;
		}
		return -1;
	}
}
