using System.Collections.Generic;

public class PhoneMsgShortMsgData
{
	public readonly int ShortMsgId;

	public bool IsRead;

	public bool IsReceived;

	public long UnLockTime;

	public int LatestProgress;

	public Dictionary<int, int> SelectedOptionsDict = new Dictionary<int, int>();

	public PhoneMsgShortMsgData(int shortMsgId)
	{
		ShortMsgId = shortMsgId;
	}
}
