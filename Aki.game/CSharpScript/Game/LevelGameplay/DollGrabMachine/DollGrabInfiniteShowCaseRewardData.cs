namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class DollGrabInfiniteShowCaseRewardData : IDollGrabInfiniteShowCaseRewardData
{
	public required int DropId { get; set; }

	public required int GetRewardIndex { get; set; }

	public required int NextRewardIndex { get; set; }
}
