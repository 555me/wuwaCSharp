using CSharpScript.Game.Module.Util;
using UnrealEngine;

public static class FavorExpItemFactory
{
	public static ILayoutItem<RoleFavorHintItem> InitFavorExpItem(object roleFavorHintData, UUIItem uiItem, int index)
	{
		RoleFavorHintItem value = new RoleFavorHintItem((RoleFavorHintData)roleFavorHintData, uiItem);
		return new LayoutItem<RoleFavorHintItem>
		{
			Key = index,
			Value = value
		};
	}
}
