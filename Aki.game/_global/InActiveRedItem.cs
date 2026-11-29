using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InActiveRedItem : UiPanelBase
{
	private enum EComponent
	{
		LockItem,
		TextInActive,
		DetailButton
	}

	private Action OnClickDetailButtonCall = () =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnDetailButtonClick));
		BtnBindInfo = list2;
	}

	private void OnDetailButtonClick()
	{
		OnClickDetailButtonCall();
	}

	public void BindDetailButtonCall(Action call)
	{
		OnClickDetailButtonCall = call;
	}

	public void SetDetailButtonVisible(bool visible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(visible);
	}

	public void SetLockItemVisible(bool visible)
	{
		GetItem(0).SetUIActive(visible);
	}

	public void SetText(string? textStringId, params object[] args)
	{
		UUIText text = GetText(1);
		LguiUtil.Instance.TrySetLocalTextNew(text, textStringId, args);
	}
}
