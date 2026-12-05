using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PinballFilterIconView : UiPanelBase
{
	private enum EPinballFilterIconComponent
	{
		SprBg,
		TexIcon
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void SetIcon(bool bVisible, string iconPath = "")
	{
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(bVisible);
		}
		if (!StringUtils.IsBlank(iconPath))
		{
			TrySetTextureByPath(iconPath, GetTexture(1));
		}
	}

	public void SetBgChangeColor(bool needChangeColor, Nullable changeColor = null)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetChangeColor(needChangeColor, ref changeColor);
		}
	}
}
