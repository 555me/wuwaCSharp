namespace CSharpScript.Game.Module.HonamiStory;

public interface IPickUpItemInfo
{
	HonamiStoryItemDataBase ItemData { get; set; }

	Entity EntitySelf { get; set; }
}
