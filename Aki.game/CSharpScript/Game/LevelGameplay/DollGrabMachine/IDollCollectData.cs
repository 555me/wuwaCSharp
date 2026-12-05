namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public interface IDollCollectData
{
	int CurrentCollectCount { get; set; }

	int TotalCollectCount { get; set; }

	int CurrentCollectItemCount { get; set; }

	int TotalCollectItemCount { get; set; }
}
