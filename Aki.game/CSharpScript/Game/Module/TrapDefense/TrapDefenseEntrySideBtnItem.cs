using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseEntrySideBtnItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Button = 0;

		public const int ButtonText = 1;

		public const int RedDot = 2;

		public const int TextProgress = 3;
	}

	private ERedDotName? RedDotName;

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
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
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

	public void SetText(string text)
	{
		UUIText text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetProgressText(string text)
	{
		UUIText text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetProgressTextWithLabel(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textId, args);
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
		GetText(1).ShowTextNew(text);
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

	public void SetRedDotVisible(bool bVisible)
	{
		GetItem(2).SetUIActive(bVisible);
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

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(2));
			RedDotName = null;
		}
	}
}
