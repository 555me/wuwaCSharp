using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ButtonSpriteItem : UiPanelBase
{
	private class EButtonItemDefine
	{
		public const int Button = 0;

		public const int Sprite = 1;

		public const int RedDot = 2;
	}

	private ERedDotName? RedDotName;

	private int RedDotUid;

	private Action? ButtonFunction;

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
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	private void ButtonClick()
	{
		if (ButtonFunction != null)
		{
			ButtonFunction();
		}
	}

	public UUIButtonComponent? GetBtn()
	{
		return GetButton(0);
	}

	public void SetButtonAllowEventBubbleUp(bool value)
	{
		UUIButtonComponent button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).AllowEventBubbleUp = value;
		}
	}

	public void SetEnableClick(bool state)
	{
		UUIButtonComponent button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(state);
		}
	}

	public void SetFunction(Action buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void SetSpriteVisible(bool bVisible)
	{
		((UUIItem)GetSprite(1)).SetUIActive(bVisible);
	}

	public void SetSprite(string path)
	{
		UUISprite sprite = GetSprite(1);
		((UUIItem)sprite).SetUIActive(false);
		SetSpriteByPath(path, sprite, setSize: false, null, (bool success) =>
		{
			((UUIItem)sprite).SetUIActive(success);
		});
	}

	public void SetRedDotVisible(bool bVisible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			UnBindRedDot();
			RedDotName = redDotName;
			RedDotUid = uId;
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(redDotName, item, null, uId);
			}
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(2);
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, item, RedDotUid);
			RedDotName = null;
			RedDotUid = 0;
		}
	}
}
