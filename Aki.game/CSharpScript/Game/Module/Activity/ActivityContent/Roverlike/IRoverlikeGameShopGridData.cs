namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeGameShopGridData
{
	int IncId { get; set; }

	int ShowItemId { get; set; }

	ERoverlikeGameShopItemType Type { get; set; }

	int FinalPrice { get; set; }

	int OriginalPrice { get; set; }

	bool IsBought { get; set; }

	bool IsSelected { get; set; }
}
