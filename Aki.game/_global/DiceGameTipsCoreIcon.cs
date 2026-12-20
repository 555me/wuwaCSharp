using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameTipsCoreIcon : UiPanelBase
{
	private static class EComponents
	{
		public const int BtnCoreItem = 0;

		public const int TexIcon = 1;

		public const int TexIconPoint = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	internal void Refresh(int configId, int level, bool gray, bool inBattle)
	{
		string itemIcon = DiceGamePresentationConfig.GetItemIcon(configId, level);
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!string.IsNullOrEmpty(itemIcon));
		}
		if (texture != null && !string.IsNullOrEmpty(itemIcon))
		{
			SetTextureShowUntilLoaded(itemIcon, texture);
			((UUIBatchGeometryRenderable)texture).SetIsGray(gray);
		}
		UUITexture? texture2 = GetTexture(2);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(inBattle && configId == 80894003);
		}
	}
}
