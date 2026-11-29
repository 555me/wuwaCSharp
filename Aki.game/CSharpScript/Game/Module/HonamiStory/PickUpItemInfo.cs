namespace CSharpScript.Game.Module.HonamiStory;

public class PickUpItemInfo : IPickUpItemInfo
{
	public HonamiStoryItemDataBase ItemData { get; set; }

	public Entity EntitySelf { get; set; }
}
