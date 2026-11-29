namespace CSharpScript.Game.Module.HonamiStory;

public interface IHonamiStoryItemSellInfo
{
	HonamiStoryItemDataBase ItemData { get; set; }

	EHonamiStoryBackpack BackpackType { get; set; }
}
