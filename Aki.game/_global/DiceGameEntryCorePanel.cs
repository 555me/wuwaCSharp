using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameEntryCorePanel : UiPanelBase
{
	private class EComponents
	{
		public const int BtnCoreItem = 0;

		public const int TexIcon = 1;

		public const int TexIconPoint = 2;

		public const int SprChange = 3;
	}

	private int ConfigId;

	internal Action? OnClick;

	internal bool ShowChangeIndicator;

	internal bool Interactive = true;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ShowDetails));
		BtnBindInfo = list2;
	}

	internal void Refresh(int configId)
	{
		ConfigId = configId;
		UUITexture texture = GetTexture(1);
		string itemIcon = DiceGamePresentationConfig.GetItemIcon(configId);
		bool flag = !string.IsNullOrEmpty(itemIcon);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureByPath(itemIcon, texture);
		}
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(Interactive && OnClick != null);
		}
		ApplyMarkVisible();
	}

	protected override void OnAfterShow()
	{
		ApplyMarkVisible();
	}

	private void ApplyMarkVisible()
	{
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(ConfigId == 80894003);
		}
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(ShowChangeIndicator);
		}
	}

	private void ShowDetails()
	{
		OnClick?.Invoke();
	}
}
