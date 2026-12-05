namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerSeasonScoreData
{
	int Score { get; set; }

	int PrevScore { get; set; }

	int TotalScore { get; set; }

	int CurScore { get; set; }

	bool IsReceived { get; set; }

	int DropId { get; set; }

	int MotorPreviewId { get; set; }

	int WeaponPreviewId { get; set; }

	string PreviewIcon { get; set; }
}
