namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;

public interface IRhythmShipSubLevelRatingData
{
	int PlayerId { get; set; }

	string NameText { get; set; }

	int RoleId { get; set; }

	int Score { get; set; }

	int Accuracy { get; set; }

	int? RankingNumber { get; set; }
}
