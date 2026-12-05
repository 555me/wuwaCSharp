namespace CSharpScript.Game.Module.Roguelike;

public interface IBossChallengeStateVisibility
{
	bool ShowUnlock { get; set; }

	bool ShowEmptyIcon { get; set; }

	bool ShowFinished { get; set; }
}
