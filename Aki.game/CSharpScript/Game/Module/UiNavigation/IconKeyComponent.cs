using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class IconKeyComponent : KeyBaseComponent
{
	private enum EChildType
	{
		KeyTexture,
		LongPreItem,
		CircleItem,
		SquareItem,
		NameText,
		LongPreTipTexture
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(4, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(0, typeof(UUITexture)),
			(5, typeof(UUITexture))
		};
	}

	protected override UUIText GetNameText()
	{
		return GetText(4);
	}

	protected override UUITexture GetKeyTexture()
	{
		return GetTexture(0);
	}

	protected override UUIItem GetLongPressItem()
	{
		return GetItem(1);
	}

	protected override UUIItem GetCircleItem()
	{
		return GetItem(2);
	}

	protected override UUIItem GetSquareItem()
	{
		return GetItem(3);
	}

	protected override UUITexture GetLongPressTipTexture()
	{
		return GetTexture(5);
	}
}
