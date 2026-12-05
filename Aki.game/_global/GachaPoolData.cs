public class GachaPoolData
{
	public ProtoGachaInfo GachaInfo { get; set; }

	public ProtoGachaPoolInfo PoolInfo { get; set; }

	public GachaPoolData(ProtoGachaInfo gachaInfo, ProtoGachaPoolInfo poolInfo)
	{
		GachaInfo = gachaInfo;
		PoolInfo = poolInfo;
	}
}
