using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

public abstract class CommonBaseCardItem<TItemData> : CardItemBase<TItemData>
{
	private static class EComponents
	{
		public const int CardItem = 0;

		public const int ContentItem = 2;

		public const int SpineRootItem = 13;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(13, typeof(UUIItem))
		};
	}

	protected UUIItem GetCardRootItem()
	{
		return GetItem(0);
	}

	protected UUIItem GetContentRootItem()
	{
		return GetItem(2);
	}

	protected UUIItem GetSpineRootItem()
	{
		return GetItem(13);
	}
}
