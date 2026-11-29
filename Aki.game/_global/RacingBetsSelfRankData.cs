using System.Runtime.CompilerServices;
using Aki.Protocol;

public class RacingBetsSelfRankData : IRacingBetsSelfRankData
{
	public RacingBetsRankStatus RankStatus
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int RankNum { get; set; }

	public int HeadIcon { get; set; }

	public string Name { get; set; }

	public int HitNum { get; set; }

	public int CashNum { get; set; }
}
