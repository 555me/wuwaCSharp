namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeBlessingItemData
{
	int BlessId { get; set; }

	int? IncId { get; set; }

	bool? AllowToggleInteract { get; set; }

	bool? IsUp { get; set; }

	bool? CheckSameSlot { get; set; }

	bool? ShowRecommend { get; set; }
}
