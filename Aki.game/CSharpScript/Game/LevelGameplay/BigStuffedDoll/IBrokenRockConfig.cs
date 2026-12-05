namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

public interface IBrokenRockConfig
{
	int Id { get; }

	int[] Rings { get; }

	int ScoreMax { get; }

	int ScoreUp { get; }

	int ScoreDown { get; }

	int GlobalTime { get; }

	int NormalSkill { get; }

	int FinishSkill { get; }

	string EntityUid { get; }
}
