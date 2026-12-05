using System.Collections.Generic;

public class HonamiStorySettleFailViewParams : IHonamiStorySettleFailViewParams
{
	public List<IHonamiStorySettleItemParams> DisplayItems { get; set; } = new List<IHonamiStorySettleItemParams>();

	public int TotalReward { get; set; }

	public bool IsNewRecord { get; set; }

	public int FailAddProportion { get; set; }
}
