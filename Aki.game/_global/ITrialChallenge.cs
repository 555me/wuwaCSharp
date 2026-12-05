using System.Collections.Generic;

public interface ITrialChallenge
{
	int BoardId { get; set; }

	IReadOnlyList<ITrialSubChallenge> SubChallenges { get; set; }
}
