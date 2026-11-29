using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerPropAttrItem : GridProxyAbstract<RoleTowerPropAttrData>
{
	private static class EChildType
	{
		public const int TexIcon = 0;

		public const int TxtAttributeTxt = 1;

		public const int TxtNumber = 2;

		public const int SprBg = 3;

		public const int SprBgLight = 4;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite))
		};
	}

	public override void Refresh(RoleTowerPropAttrData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.AttrName);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(data.AttrValue, true);
		}
		UUITexture texture = GetTexture(0);
		if (texture != null && !string.IsNullOrEmpty(data.IconPath))
		{
			SetTextureByPath(data.IconPath, texture);
		}
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!data.IsHighlight);
		}
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data.IsHighlight);
		}
	}

	public override object GetKey(RoleTowerPropAttrData data, int displayIndex)
	{
		return displayIndex;
	}
}
