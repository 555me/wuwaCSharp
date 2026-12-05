using System.Collections.Generic;

public class HonamiStorySettleSuccessViewParams : IHonamiStorySettleSuccessViewParams
{
	public List<IHonamiStorySettleItemParams> DisplayItems { get; set; } = new List<IHonamiStorySettleItemParams>();

	public int TotalReward { get; set; }

	public bool IsNewRecord { get; set; }
}
