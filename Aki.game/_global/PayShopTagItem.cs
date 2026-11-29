using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PayShopTagItem : UiPanelBase
{
	private class EComponents
	{
		public const int Text = 0;

		public const int TextureMask = 1;
	}

	public int TextParam;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void SetText(string text)
	{
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetTextByTextId(string textId, int param = 0)
	{
		TextParam = param;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, new _003C_003Ez__ReadOnlySingleElementList<object>(param));
	}

	public void SetMaskVisible(bool isVisible)
	{
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(isVisible);
		}
	}
}
