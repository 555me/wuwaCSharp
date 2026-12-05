using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class ScratchTicketRoundResult
{
	public List<ScratchTicketRewardResult> RewardList { get; set; } = new List<ScratchTicketRewardResult>();

	public float DelayInterval { get; set; }

	public string SequenceName { get; set; }
}
