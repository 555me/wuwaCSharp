using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlMainButtonItem : UiPanelBase
{
	private enum EComponentDefine
	{
		TxtProgress,
		RedDot,
		Btn
	}

	private Action OnClickInternal = () =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public void SetOnClick(Action onClick)
	{
		OnClickInternal = onClick;
	}

	public void SetProgressText(string text)
	{
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetProgressText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}

	public void SetRedDotVisible(bool value)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(value);
		}
	}

	public void BindRedDot(object _, int? __ = null)
	{
	}

	public void UnBindRedDot()
	{
	}

	private void OnClick()
	{
		OnClickInternal();
	}
}
