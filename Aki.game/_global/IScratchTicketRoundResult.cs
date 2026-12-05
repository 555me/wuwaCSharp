using System.Collections.Generic;

public interface IScratchTicketRoundResult
{
	List<ScratchTicketRewardResult> RewardList { get; set; }

	float DelayInterval { get; set; }

	string SequenceName { get; set; }
}
