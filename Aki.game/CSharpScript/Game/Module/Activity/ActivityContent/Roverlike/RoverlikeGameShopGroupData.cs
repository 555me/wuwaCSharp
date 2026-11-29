using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGameShopGroupData : IRoverlikeGameShopGroupData
{
	public ERoverlikeGameShopItemType GroupType { get; set; }

	public string TitleTextKey { get; set; }

	public List<IRoverlikeGameShopGridData> Grids { get; set; }
}
