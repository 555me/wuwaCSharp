namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBlessingItemData : IRoverlikeBlessingItemData
{
	public int BlessId { get; set; }

	public int? IncId { get; set; }

	public bool? AllowToggleInteract { get; set; }

	public bool? IsUp { get; set; }

	public bool? CheckSameSlot { get; set; }

	public bool? ShowRecommend { get; set; }
}
