namespace CSharpScript.Game.LevelGamePlay.TuningStand;

public interface ITuningStateData
{
	EGridBelongType State { get; set; }

	int? Prev { get; set; }

	int? Next { get; set; }
}
