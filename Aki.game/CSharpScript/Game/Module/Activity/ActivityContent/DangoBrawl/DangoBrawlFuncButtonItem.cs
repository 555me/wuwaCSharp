using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlFuncButtonItem : UiPanelBase
{
	private enum EComponentDefine
	{
		RedDot,
		Btn
	}

	private int FunctionId;

	private Action OnClickInternal = () =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public void SetOnClick(Action onClick)
	{
		OnClickInternal = onClick;
	}

	public void SetFunctionId(int functionId)
	{
		FunctionId = functionId;
	}

	public void SetButtonState()
	{
		if (FunctionId <= 0)
		{
			SetUiActive(visibility: true);
		}
		else
		{
			SetUiActive(FunctionModel.Instance.IsOpen(FunctionId));
		}
	}

	public void SetRedDotVisible(bool value)
	{
		UUIItem? item = GetItem(0);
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
