using System.Collections.Generic;

public interface IHonamiStorySettleSuccessViewParams
{
	List<IHonamiStorySettleItemParams> DisplayItems { get; }

	int TotalReward { get; }

	bool IsNewRecord { get; }
}
