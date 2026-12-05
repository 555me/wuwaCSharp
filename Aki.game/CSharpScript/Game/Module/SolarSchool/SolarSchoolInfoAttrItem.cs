using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoAttrItem : GridProxyAbstract<SolarSchoolInfoAttrData>
{
	private class EComponents
	{
		public const int TexIcon = 0;

		public const int TexScore = 1;

		public const int TxtName = 2;

		public const int TxtValue = 3;

		public const int SldHorDefault = 4;

		public const int SprScratch = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISliderComponent));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(SolarSchoolInfoAttrData data, bool isSelected, int gridIndex)
	{
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(SolarSchoolGamePlayModel.Instance.PlayerData.IsAttrImportant(data.Attr));
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), data.NameTextId);
		TrySetTextureByPath(data.IconPath, GetTexture(0));
		TrySetTextureByPath(data.RankIconPath, GetTexture(1));
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(data.Value.ToString(), true);
		}
		UUISliderComponent? slider = GetSlider(4);
		if (slider != null)
		{
			slider.SetValue(data.RankRatio, true);
		}
	}
}
