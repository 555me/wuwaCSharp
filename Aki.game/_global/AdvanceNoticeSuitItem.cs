using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class AdvanceNoticeSuitItem : GridProxyAbstract<string>
{
	private class ECom
	{
		public const int ElementBgSprite = 0;

		public const int ElementIconTexture = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture))
		};
	}

	public override void Refresh(string data, bool isSelected, int gridIndex)
	{
		SetTextureByPath(data, GetTexture(1));
	}
}
