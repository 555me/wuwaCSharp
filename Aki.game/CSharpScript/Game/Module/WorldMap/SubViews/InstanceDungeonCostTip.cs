using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews;

public class InstanceDungeonCostTip : UiPanelBase
{
	public static class EInstanceDungeonCostTipChildCom
	{
		public const int TxtL = 0;

		public const int TxtR = 1;

		public const int BtnHelp = 2;

		public const int Icon = 3;

		public const int SprStar = 4;

		public const int SprScaleIcon = 5;

		public const int SprLeftIcon = 6;
	}

	private Action? OnClickDelegate;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickHelp));
		BtnBindInfo = list2;
	}

	private void OnClickHelp()
	{
		OnClickDelegate?.Invoke();
	}

	public void SetClickHelpFunc(Action func)
	{
		OnClickDelegate = func;
	}

	public void SetLeftText(string text)
	{
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetLeftTextNew(string textStringId, params object?[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId, args);
	}

	public void SetRightText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetHelpButtonVisible(bool visible)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(visible);
		}
	}

	public void SetIconVisible(bool visible)
	{
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(visible);
		}
	}

	public void SetStarVisible(bool visible)
	{
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(visible);
		}
	}

	public void SetIconByPath(string path)
	{
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		SetTextureByPath(path, GetTexture(3));
	}

	public void SetIconByItemId(int itemId)
	{
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		SetItemIcon(GetTexture(3), itemId);
	}

	public void SetSprStarByPath(string path)
	{
		UUISprite sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		SetSpriteByPath(path, sprite, setSize: false);
	}

	public void SetSprStarChangeColor(bool useChangeColor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(4);
		if (sprite != null)
		{
			bool flag = useChangeColor;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag, ref val);
		}
	}

	public void SetLeftIconActive(bool active)
	{
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(active);
		}
	}

	public void SetLeftIconSpriteByPath(string path)
	{
		UUISprite sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
			SetSpriteByPath(path, sprite, setSize: false);
		}
	}
}
