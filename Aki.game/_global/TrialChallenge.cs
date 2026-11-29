using System.Collections.Generic;

public class TrialChallenge : ITrialChallenge
{
	public int BoardId { get; set; }

	public IReadOnlyList<ITrialSubChallenge> SubChallenges { get; set; }
}
