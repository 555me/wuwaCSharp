namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGameShopGridData : IRoverlikeGameShopGridData
{
	public int IncId { get; set; }

	public int ShowItemId { get; set; }

	public ERoverlikeGameShopItemType Type { get; set; }

	public int FinalPrice { get; set; }

	public int OriginalPrice { get; set; }

	public bool IsBought { get; set; }

	public bool IsSelected { get; set; }
}
