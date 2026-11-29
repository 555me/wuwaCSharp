using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ButtonItem : UiPanelBase
{
	private static class EButtonItemDefine
	{
		public const int Button = 0;

		public const int ButtonText = 1;

		public const int RedDot = 2;
	}

	private int Data;

	private ERedDotName? RedDotName;

	private Action<int>? ButtonFunction;

	public ButtonItem(UUIItem? uiItem = null)
	{
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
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
		span[num2] = (1, typeof(UUIText));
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
			ButtonFunction(Data);
		}
	}

	public void SetButtonAllowEventBubbleUp(bool value)
	{
		UUIButtonComponent button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).AllowEventBubbleUp = value;
		}
	}

	public void SetText(string text)
	{
		UUIText text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetLocalText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalText(GetText(1), textId, args);
	}

	public void SetLocalTextNew(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void TrySetLocalTextNew(string textId, params object[] args)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), textId, args);
	}

	public void SetShowText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.ShowTextNew(text);
		}
	}

	public void SetTextShowState(bool state)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(state);
		}
	}

	public void SetData(int data)
	{
		Data = data;
	}

	public void SetEnableClick(bool state)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(state);
		}
	}

	public void SetFunction(Action<int> buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void ExecuteButtonFunction()
	{
		if (ButtonFunction != null)
		{
			ButtonFunction(Data);
		}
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
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(redDotName, item, null, uId);
			}
		}
	}

	public void BindGivenUid(ERedDotName redDotName, int uId)
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			RedDotName = redDotName;
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(redDotName, item, null, uId);
			}
		}
	}

	public void UnBindGivenUid(int uId)
	{
		UUIItem item = GetItem(2);
		if (item != null && RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, item, uId);
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
		}
	}

	public UUIButtonComponent? GetBtn()
	{
		return GetButton(0);
	}
}
