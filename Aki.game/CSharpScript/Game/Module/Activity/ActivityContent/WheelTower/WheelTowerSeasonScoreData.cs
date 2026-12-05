namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerSeasonScoreData : IWheelTowerSeasonScoreData
{
	public int Score { get; set; }

	public int PrevScore { get; set; }

	public int TotalScore { get; set; }

	public int CurScore { get; set; }

	public bool IsReceived { get; set; }

	public int DropId { get; set; }

	public int MotorPreviewId { get; set; }

	public int WeaponPreviewId { get; set; }

	public string PreviewIcon { get; set; }
}
