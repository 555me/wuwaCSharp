using System.Collections.Generic;

public class ScratchTicketRoundResult : IScratchTicketRoundResult
{
	public List<ScratchTicketRewardResult> RewardList { get; set; }

	public float DelayInterval { get; set; }

	public string SequenceName { get; set; }
}
