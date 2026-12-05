namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

public class BrokenRockConfig : IBrokenRockConfig
{
	public int Id { get; set; }

	public int[] Rings { get; set; }

	public int ScoreMax { get; set; }

	public int ScoreUp { get; set; }

	public int ScoreDown { get; set; }

	public int GlobalTime { get; set; }

	public int NormalSkill { get; set; }

	public int FinishSkill { get; set; }

	public string EntityUid { get; set; }
}
