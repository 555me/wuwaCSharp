using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonWarningItem : UiPanelBase
{
	private class EComponent
	{
		public const int ItemSelf = 0;

		public const int TextureIcon = 1;

		public const int TextTip = 2;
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
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetWarningIcon(string iconPath)
	{
		SetTextureByPath(iconPath, GetTexture(1));
	}

	public void SetIconVisible(bool visible)
	{
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(visible);
		}
	}

	public void SetLocalText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalText(GetText(2), textId, args);
	}

	public void SetLocalTextNew(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textId, args);
	}

	public void TrySetLocalTextNew(string textId, params object[] args)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), textId, args);
	}

	public void SetShowText(string text)
	{
		GetText(2).SetText(text, true);
	}

	public void SetTextShowState(bool state)
	{
		((UUIItem)GetText(2)).SetUIActive(state);
	}
}
