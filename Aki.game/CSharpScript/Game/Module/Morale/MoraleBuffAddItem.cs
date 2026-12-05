using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleBuffAddItem : GridProxyAbstract<IMoraleBuffAddItemData>
{
	private class EChildType
	{
		public const int TextureIcon = 0;

		public const int TxtName = 1;

		public const int TxtValue = 2;
	}

	public IMoraleBuffAddItemData ItemData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(IMoraleBuffAddItemData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(IMoraleBuffAddItemData data)
	{
		ItemData = data;
		UUITexture texture = GetTexture(0);
		SetTextureByPath(data.IconPath, texture);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(data.NameKey);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(data.Value, true);
		}
	}
}
