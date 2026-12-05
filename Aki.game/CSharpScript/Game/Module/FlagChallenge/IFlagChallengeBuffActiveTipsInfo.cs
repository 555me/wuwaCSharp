namespace CSharpScript.Game.Module.FlagChallenge;

public interface IFlagChallengeBuffActiveTipsInfo
{
	int BuffId { get; set; }

	EFlagChallengeBuffStatus State { get; set; }
}
