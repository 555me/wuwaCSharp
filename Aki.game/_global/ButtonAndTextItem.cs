using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ButtonAndTextItem : UiPanelBase
{
	private class EButtonItemDefine
	{
		public const int Button = 0;

		public const int Text = 1;
	}

	private Action? OnCallback;

	public ButtonAndTextItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public void RefreshText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalText(GetText(1), textId, args);
	}

	public void RefreshTextNew(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetText(string content)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(content, true);
		}
	}

	public void SetTextColor(FColor newColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetColor(newColor);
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
		if (OnCallback == null)
		{
			OnCallback = onCallback;
		}
	}

	private void OnClick()
	{
		if (OnCallback != null)
		{
			OnCallback();
		}
	}
}
