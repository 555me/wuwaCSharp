using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeSelectButton : UiPanelBase
{
	private class ERoverlikeSelectButton
	{
		public const int Button = 0;

		public const int TxtName = 1;

		public const int RedDotItem = 2;

		public const int SprIcon = 3;

		public const int SprLock = 4;

		public const int TexIcon = 5;

		public const int StarList = 6;
	}

	private Action? ClickCallback;

	private GenericLayout<RoverlikeLootStarItem, bool>? StarLayout;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		StarLayout = new GenericLayout<RoverlikeLootStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(6), CreateStarItem);
		SetLock(locked: false);
	}

	private void OnClick()
	{
		ClickCallback?.Invoke();
	}

	public void SetClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	public void SetText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetLocalTextNew(string textId, params IReadOnlyList<object?> args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetImage(string path)
	{
		UUITexture texture = GetTexture(5);
		if (texture != null)
		{
			if (!string.IsNullOrEmpty(path))
			{
				((UUIItem)texture).SetUIActive(true);
				SetTextureByPath(path, texture);
			}
			else
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
	}

	public void SetLock(bool locked, bool interactiveWhenLocked = false)
	{
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(locked);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!locked);
		}
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!locked | interactiveWhenLocked);
		}
	}

	public void SetStars(int level, int maxLevel)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < maxLevel; i++)
		{
			list.Add(i < level);
		}
		StarLayout?.RefreshByData(list);
	}

	public void SetStarListActive(bool active)
	{
		StarLayout?.SetActive(active);
	}

	private RoverlikeLootStarItem CreateStarItem()
	{
		return new RoverlikeLootStarItem();
	}
}
