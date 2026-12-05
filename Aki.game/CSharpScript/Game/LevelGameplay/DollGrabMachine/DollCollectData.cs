namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class DollCollectData : IDollCollectData
{
	public required int CurrentCollectCount { get; set; }

	public required int TotalCollectCount { get; set; }

	public required int CurrentCollectItemCount { get; set; }

	public required int TotalCollectItemCount { get; set; }
}
