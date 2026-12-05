using Aki.Config;

public interface ITrialSubChallenge
{
	BlackSwordGameplay Config { get; set; }

	bool Unlocked { get; set; }

	bool Completed { get; set; }
}
