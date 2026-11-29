public class WuWuTaskPackData
{
	public int TaskPackId;

	public long UnlockTime;

	public bool HadReward;

	public int PrePackCfgId;

	public bool IsUnlock => (double)UnlockTime <= TimeUtil.Instance.GetServerTime();
}
