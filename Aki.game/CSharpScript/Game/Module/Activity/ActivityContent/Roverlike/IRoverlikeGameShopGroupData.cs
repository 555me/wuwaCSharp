using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeGameShopGroupData
{
	ERoverlikeGameShopItemType GroupType { get; set; }

	string TitleTextKey { get; set; }

	List<IRoverlikeGameShopGridData> Grids { get; set; }
}
