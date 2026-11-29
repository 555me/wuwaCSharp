public class OnlineApplyData
{
	private readonly int PlayerIdInternal;

	private readonly double RefuseTimestampInternal;

	private readonly string NameInternal;

	private readonly int LevelInternal;

	private readonly int HeadIdInternal;

	public string ThirdOnlineId = "";

	public double ApplyTimeLeftTime => RefuseTimestampInternal - TimeUtil.Instance.GetServerTime();

	public int PlayerId => PlayerIdInternal;

	public double RefuseTimestamp => RefuseTimestampInternal;

	public int Level => LevelInternal;

	public string Name => NameInternal;

	public int HeadId => HeadIdInternal;

	public OnlineApplyData(string name, int playerId, double refuseTimestamp, int headId, int level, string thirdOnlineId)
	{
		NameInternal = name;
		PlayerIdInternal = playerId;
		RefuseTimestampInternal = refuseTimestamp;
		HeadIdInternal = headId;
		LevelInternal = level;
		ThirdOnlineId = thirdOnlineId;
	}
}
