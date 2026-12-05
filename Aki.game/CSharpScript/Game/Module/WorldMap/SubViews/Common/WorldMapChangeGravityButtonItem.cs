using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Common;

public class WorldMapChangeGravityButtonItem : UiPanelBase
{
	public static class EButtonItemDefine
	{
		public const int Button = 0;

		public const int Sprite = 1;

		public const int Text = 2;

		public const int SpriteTransition = 3;
	}

	private Action? ButtonFunction;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISpriteTransition));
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
		ButtonFunction?.Invoke();
	}

	public void SetEnableClick(bool state)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(state);
		}
	}

	public void SetFunction(Action buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void SetSprite(string path)
	{
		UUISprite sprite = GetSprite(1);
		((UUIItem)sprite).SetUIActive(false);
		SetSpriteByPath(path, sprite, setSize: false, null, (bool success) =>
		{
			GetUiSpriteTransition(3).SetAllTransitionSprite(((UUISpriteBase)sprite).GetSprite());
			((UUIItem)sprite).SetUIActive(success);
		});
	}
}
