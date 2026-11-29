namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerMedalGroupData : IWheelTowerMedalGroupData
{
	public int GroupId { get; set; }

	public int SeasonId { get; set; }

	public int CycleId { get; set; }

	public int Progress { get; set; }

	public long CompleteTime { get; set; }

	public int CurrentMedalId { get; set; }

	public int NextMedalId { get; set; }

	public int CurrentTarget { get; set; }

	public bool IsMaxLevel { get; set; }
}
