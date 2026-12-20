using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGamePrepareWeatherPanel : UiPanelBase
{
	private class EComponents
	{
		public const int TexWeather = 0;

		public const int PnlRoundNum = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	internal void Refresh(string? icon)
	{
		UUITexture texture = GetTexture(0);
		bool flag = DiceGamePresentationConfig.IsValidAssetPath(icon);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag && texture != null)
		{
			SetTextureByPath(icon, texture);
		}
	}
}
