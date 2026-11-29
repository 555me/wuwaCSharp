using System.Collections.Generic;

public interface IHonamiStorySettleFailViewParams
{
	List<IHonamiStorySettleItemParams> DisplayItems { get; }

	int TotalReward { get; }

	bool IsNewRecord { get; }

	int FailAddProportion { get; }
}
