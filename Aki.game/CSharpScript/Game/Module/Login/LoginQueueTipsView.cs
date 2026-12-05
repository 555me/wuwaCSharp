using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Login;

public class LoginQueueTipsView : UiTickViewBase
{
	private LoginQueueConfig? LoginQueueConfig;

	private float AddTimeMs;

	public LoginQueueTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(QuitButton));
		BtnBindInfo = list2;
	}

	private void QuitButton()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		if (LoginModel.Instance.HasAutoLoginPromise())
		{
			LoginModel.Instance.FinishAutoLoginPromise(value: false);
		}
	}

	protected override void OnStart()
	{
		LoginQueueConfig = OpenParam as LoginQueueConfig;
		int? num = LoginQueueConfig?.ClientWaitingMode;
		if (!num.HasValue)
		{
			return;
		}
		switch (num.GetValueOrDefault())
		{
		case 0:
		{
			UUIText? text4 = GetText(0);
			if (text4 != null)
			{
				text4.ShowTextNew("NormalWaitTipsText");
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "ExpectWaitingTimeText", new _003C_003Ez__ReadOnlySingleElementList<object>(Math.Floor((double)LoginQueueConfig.ClientWaitingTime / TimeUtil.Instance.Minute + 0.5).ToString().PadLeft(2, '0')));
			RefreshAddTimeText();
			break;
		}
		case 1:
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.ShowTextNew("specialWaitTipsText");
			}
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UUIText? text3 = GetText(2);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(false);
			}
			break;
		}
		}
	}

	protected override void OnTick(float delta)
	{
		AddTimeMs += delta;
		RefreshAddTimeText();
	}

	private void RefreshAddTimeText()
	{
		UUIText text = GetText(2);
		if (text != null && ((UUIItem)text).IsUIActiveInHierarchy())
		{
			double num = Math.Floor(TimeUtil.Instance.SetTimeSecond(AddTimeMs) + 0.5);
			double num2 = Math.Floor(num / TimeUtil.Instance.Minute);
			double num3 = num % TimeUtil.Instance.Minute;
			LguiUtil.Instance.SetLocalTextNew(text, "AddWaitingTimeText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				num2.ToString().PadLeft(2, '0'),
				num3.ToString().PadLeft(2, '0')
			}));
		}
	}
}
