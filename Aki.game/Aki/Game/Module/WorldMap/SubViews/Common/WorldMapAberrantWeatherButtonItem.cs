using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.WorldMap.SubViews.Common;

public class WorldMapAberrantWeatherButtonItem : UiPanelBase
{
	public static class EButtonItemDefine
	{
		public const int Button = 0;

		public const int PanelBar = 1;

		public const int TextureBar = 2;

		public const int WeatherIcon = 3;

		public const int PanelLock = 4;

		public const int LockWeatherIcon = 5;
	}

	private Action? _buttonFunction;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	private void ButtonClick()
	{
		_buttonFunction?.Invoke();
	}

	public void SetFunction(Action buttonFunction)
	{
		_buttonFunction = buttonFunction;
	}

	public void SetLockState(bool isLocked)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!isLocked);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(isLocked);
		}
	}

	public void SetProgressColor(string? color)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(string.IsNullOrEmpty(color) ? FColor.White : FColor.FromHex(color));
		}
	}

	public void SetProgress(float progress)
	{
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			texture.SetFillAmount(Math.Clamp(progress, 0f, 1f));
		}
	}

	public void SetWeatherIcon(string? path)
	{
		TrySetTextureByPath(path, GetTexture(3));
		TrySetTextureByPath(path, GetTexture(5));
	}
}
