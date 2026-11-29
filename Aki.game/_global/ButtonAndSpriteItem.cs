using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ButtonAndSpriteItem : UiPanelBase
{
	private class EButtonItemDefine
	{
		public const int Button = 0;

		public const int Sprite = 1;

		public const int SpriteTransition = 2;
	}

	private Action? OnCallback;

	public ButtonAndSpriteItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISpriteTransition));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public void RefreshSprite(string spritePath)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(spritePath);
		SetSpriteByPath(resourcePath, GetSprite(1), setSize: false, null, RefreshAllTransitionSprite);
	}

	public void RefreshAllTransitionSprite(bool arg)
	{
		UUISpriteTransition uiSpriteTransition = GetUiSpriteTransition(2);
		if (uiSpriteTransition != null)
		{
			UUISprite sprite = GetSprite(1);
			if (sprite != null)
			{
				uiSpriteTransition.SetAllTransitionSprite(((UUISpriteBase)sprite).GetSprite());
			}
		}
	}

	public void RefreshEnable(bool isEnable)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(isEnable);
		}
	}

	public void BindCallback(Action onCallback)
	{
		OnCallback = onCallback;
	}

	private void OnClick()
	{
		if (OnCallback != null)
		{
			OnCallback();
		}
	}
}
