using System;
using System.Collections.Generic;
using UnrealEngine;

public class SmallItemGridLeftTopIconComponent : SmallItemGridComponent
{
	private static class EChildType
	{
		public const int SpriteIcon = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	protected override string GetResourceId()
	{
		return "UiItem_AddtionIcon";
	}

	protected override void OnRefresh(object? tempData)
	{
		string path = (string)tempData;
		SetSpriteByPath(path, GetSprite(0), setSize: false);
		SetActive(visibility: true);
	}
}
