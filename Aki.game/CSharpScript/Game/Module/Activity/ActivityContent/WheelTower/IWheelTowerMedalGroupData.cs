namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerMedalGroupData
{
	int GroupId { get; set; }

	int SeasonId { get; set; }

	int CycleId { get; set; }

	int Progress { get; set; }

	long CompleteTime { get; set; }

	int CurrentMedalId { get; set; }

	int NextMedalId { get; set; }

	int CurrentTarget { get; set; }

	bool IsMaxLevel { get; set; }
}
