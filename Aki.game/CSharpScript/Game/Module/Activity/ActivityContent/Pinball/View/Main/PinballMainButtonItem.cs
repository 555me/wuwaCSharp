using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;

public class PinballMainButtonItem : UiPanelBase
{
	private enum EComponent
	{
		Button,
		RedDotItem,
		TxtProgress
	}

	private int FunctionId;

	private ERedDotName? RedDotName;

	private Action? ClickCallBack;

	private Func<bool>? ShowRedDotCallback;

	private Action<UUIText?>? SetTextCallback;

	private Func<bool>? ShowCallback;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	public void SetConfigData(IPinballMainButtonConfig config)
	{
		if (config.FunctionId.HasValue)
		{
			FunctionId = config.FunctionId.Value;
		}
		if (config.ShowRedDot != null)
		{
			ShowRedDotCallback = config.ShowRedDot;
		}
		if (config.SetTextCallback != null)
		{
			SetTextCallback = config.SetTextCallback;
		}
		if (config.OnClickCallback != null)
		{
			ClickCallBack = config.OnClickCallback;
		}
		if (config.ShowCallback != null)
		{
			ShowCallback = config.ShowCallback;
		}
		if (config.RedDotName.HasValue)
		{
			RedDotName = config.RedDotName;
		}
	}

	public void SetButtonState()
	{
		bool flag = FunctionModel.Instance.IsOpen(FunctionId);
		bool flag2 = ShowCallback == null || ShowCallback();
		SetUiActive(flag & flag2);
	}

	public void SetProgressText()
	{
		if (SetTextCallback != null)
		{
			SetTextCallback(GetText(2));
			return;
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText("", true);
		}
	}

	public void SetRedDot()
	{
		if (ShowRedDotCallback != null)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(ShowRedDotCallback());
			}
		}
		else if (!RedDotName.HasValue)
		{
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	public void BindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.BindRedDot(RedDotName.Value, GetItem(1));
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(1));
		}
	}

	public void Clear()
	{
		ClickCallBack = null;
		ShowRedDotCallback = null;
		SetTextCallback = null;
		ShowCallback = null;
		UnBindRedDot();
	}

	private void ButtonClick()
	{
		ClickCallBack?.Invoke();
	}
}
