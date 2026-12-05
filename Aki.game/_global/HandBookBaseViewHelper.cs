using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public static class HandBookBaseViewHelper
{
	public static ILayoutItem<HandBookInfoTextItem> InitInfoItem(object content, UUIItem uiItem, int index)
	{
		HandBookInfoTextItem value = new HandBookInfoTextItem((string)content, uiItem);
		return new LayoutItem<HandBookInfoTextItem>
		{
			Key = index,
			Value = value
		};
	}

	public static ILayoutItem<HandBookContentItem> InitContentItem(object data, UUIItem uiItem, int index)
	{
		HandBookContentItem value = new HandBookContentItem((HandBookContentItemData)data, uiItem);
		return new LayoutItem<HandBookContentItem>
		{
			Key = index,
			Value = value
		};
	}

	public static AttributeItem InitAttributeItem()
	{
		return new AttributeItem();
	}
}
