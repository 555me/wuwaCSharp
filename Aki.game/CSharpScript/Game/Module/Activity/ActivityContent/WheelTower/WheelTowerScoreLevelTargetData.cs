namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerScoreLevelTargetData
{
	public int LevelId { get; set; }

	public int Score { get; set; }

	public WheelTowerScoreLevelTargetData(int levelId, int score)
	{
		LevelId = levelId;
		Score = score;
	}
}
