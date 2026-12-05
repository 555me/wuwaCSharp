namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public interface IDollGrabInfiniteShowCaseRewardData
{
	int DropId { get; set; }

	int GetRewardIndex { get; set; }

	int NextRewardIndex { get; set; }
}
