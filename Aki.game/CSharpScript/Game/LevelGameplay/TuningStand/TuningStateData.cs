namespace CSharpScript.Game.LevelGamePlay.TuningStand;

public class TuningStateData : ITuningStateData
{
	public EGridBelongType State { get; set; }

	public int? Prev { get; set; }

	public int? Next { get; set; }
}
