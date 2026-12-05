using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VersionPreheatSharePanel : UiPanelBase
{
	private class EComponents
	{
		public const int Texture = 0;

		public const int Name = 1;

		public const int Time = 2;

		public const int Desc = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		VersionPreheatShareData versionPreheatShareData = (VersionPreheatShareData)OpenParam;
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), versionPreheatShareData.NameTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), versionPreheatShareData.ThemeTextId);
		SetTextureByPath(versionPreheatShareData.PhotoPath, GetTexture(0));
	}
}
