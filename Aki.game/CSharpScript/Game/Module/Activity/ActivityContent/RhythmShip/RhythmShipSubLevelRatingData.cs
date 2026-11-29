namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;

public class RhythmShipSubLevelRatingData : IRhythmShipSubLevelRatingData
{
	public int PlayerId { get; set; }

	public string NameText { get; set; }

	public int RoleId { get; set; }

	public int Score { get; set; }

	public int Accuracy { get; set; }

	public int? RankingNumber { get; set; }
}
