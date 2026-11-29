using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AbyssButtonItem : UiPanelBase
{
	private enum EButtonComponent
	{
		Button,
		NumText,
		RedDot,
		NameText
	}

	private ERedDotName? RedDotName;

	public Action? ButtonCallBack;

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
		span2[num] = (0, new Action(ButtonCallBackInternal));
		BtnBindInfo = list2;
	}

	public void RefreshRedDotVisible(bool visible)
	{
		GetItem(2).SetUIActive(visible);
	}

	public void SetNumText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public void SetNameText(string text)
	{
		GetText(3).SetText(text, true);
	}

	private void ButtonCallBackInternal()
	{
		ButtonCallBack?.Invoke();
	}

	public void SetSelfInteractive(bool interactive)
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(interactive);
	}

	public void BindClickCallBack(Action callBack)
	{
		ButtonCallBack = callBack;
	}

	public void SetRedDotVisible(bool visible)
	{
		GetItem(2).SetUIActive(visible);
	}

	public void BindRedDot(ERedDotName redDotName, int? uId = null)
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			UnBindRedDot();
			RedDotName = redDotName;
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(redDotName, item, null, uId.GetValueOrDefault());
			}
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(2);
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, item);
			RedDotName = null;
		}
	}
}
